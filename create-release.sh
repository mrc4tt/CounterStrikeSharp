#!/bin/bash

set -e

DRY_RUN=false
BETA=false
NO_LOCAL=false
FORCE=false
LINUX_ONLY=false
BUILD_ONLY=false
ACT_STATUS=0
# act input for build-and-publish.yml: LOCAL runs its publish job, empty skips it.
CONFIRM_LOCAL=LOCAL

# Parse command line arguments
for arg in "$@"; do
    case $arg in
        --dry-run|-d)
            DRY_RUN=true
            echo "Running in DRY-RUN mode - no changes will be pushed"
            shift
            ;;
        --beta|-b)
            BETA=true
            echo "Running in BETA mode - will create pre-release version"
            shift
            ;;
        --no-local|-n)
            NO_LOCAL=true
            echo "Skipping local Linux build via act - only Windows will be built (by GitHub Actions)"
            shift
            ;;
        --linux-only|-l)
            LINUX_ONLY=true
            echo "LINUX-ONLY mode - re-running the local act build for the tag at HEAD, no new release"
            shift
            ;;
        --build-only)
            BUILD_ONLY=true
            echo "BUILD-ONLY mode - building every package via act at HEAD, nothing is tagged or published"
            shift
            ;;
        --force|-f)
            FORCE=true
            echo "FORCE mode - will tag current HEAD even if no new commits since last release"
            shift
            ;;
        *)
            ;;
    esac
done

# Runs build-and-publish.yml locally via act: Linux, Windows (cross-compiled)
# and managed, then (unless --build-only) uploads every zip to the GitHub release.
run_local_linux_build() {
    local tag="$1"

    if [ "$NO_LOCAL" = true ]; then
        echo "Skipping local Linux build (--no-local)."
        echo "Reminder: run it later with:"
        echo "   act workflow_dispatch -W .github/workflows/build-and-publish.yml \\"
        echo "       --input confirm_local=LOCAL \\"
        echo "       -P ubuntu-latest=catthehacker/ubuntu:full-latest \\"
        echo "       --artifact-server-path /tmp/act-artifacts \\"
        echo "       -s GITHUB_TOKEN=\$(gh auth token)"
        return 0
    fi

    # Standalone act binary, or the gh extension (gh extension install nektos/gh-act).
    local -a act_cmd=()
    if command -v act &> /dev/null; then
        act_cmd=(act)
    elif command -v gh &> /dev/null && gh act --version &> /dev/null; then
        act_cmd=(gh act)
    else
        echo "⚠️  act not installed - skipping local Linux build."
        echo "   Install: https://github.com/nektos/act or 'gh extension install nektos/gh-act'"
        echo "   Then run: ./create-release.sh --linux-only"
        return 0
    fi

    if ! docker info &> /dev/null; then
        echo "⚠️  Docker not running - skipping local Linux build."
        echo "   Start Docker and run act manually to append Linux zips to $tag."
        return 0
    fi

    if ! command -v gh &> /dev/null; then
        echo "⚠️  gh CLI not found - cannot fetch GITHUB_TOKEN for act."
        return 0
    fi

    local token
    token=$(gh auth token 2>/dev/null || true)
    if [ -z "$token" ]; then
        echo "⚠️  gh auth token returned empty - run 'gh auth login' first."
        return 0
    fi

    # act's actions/checkout copies the local working tree verbatim and ignores
    # fetch-depth: 0, so a shallow local clone reaches GitVersion as shallow and
    # it aborts ("The repository is shallow"). Unshallow every remote first -
    # must happen before the remote stash below removes non-origin remotes.
    if [ "$(git rev-parse --is-shallow-repository)" = "true" ]; then
        echo "Local repository is shallow - fetching full history for GitVersion..."
        while IFS= read -r r; do
            [ -n "$r" ] && git fetch --unshallow "$r" 2>/dev/null || true
        done < <(git remote)
        if [ "$(git rev-parse --is-shallow-repository)" = "true" ]; then
            echo "⚠️  Repository is still shallow - skipping local Linux build."
            echo "   Fix with 'git fetch --unshallow <remote>' per remote, then run act manually."
            return 0
        fi
    fi

    local artifact_dir
    artifact_dir=$(mktemp -d -t act-artifacts-XXXXXX)

    # GitVersion refuses to run on "build servers" (which act advertises as)
    # when the repo has >1 remote. Stash any non-origin remotes for the act
    # run; restore them on any exit path (success, failure, Ctrl+C).
    local -a stashed_remotes=()
    local -a stashed_urls=()
    local r
    while IFS= read -r r; do
        if [ -n "$r" ] && [ "$r" != "origin" ]; then
            stashed_remotes+=("$r")
            stashed_urls+=("$(git remote get-url "$r")")
        fi
    done < <(git remote)

    if [ "${#stashed_remotes[@]}" -gt 0 ]; then
        for r in "${stashed_remotes[@]}"; do
            git remote remove "$r"
        done
        echo "Temporarily removed non-origin remotes: ${stashed_remotes[*]}"

        # Build a restore command and register it as an EXIT trap so the
        # remotes come back even if act fails or the user Ctrl+Cs.
        local restore_cmd=""
        local i
        for i in "${!stashed_remotes[@]}"; do
            restore_cmd+="git remote add '${stashed_remotes[$i]}' '${stashed_urls[$i]}' 2>/dev/null; "
        done
        trap "$restore_cmd ${EXIT_RESTORE:-}" EXIT
    fi

    echo ""
    echo "Running local Linux build via act (this takes a few minutes)..."
    echo "   Artifacts: $artifact_dir"
    echo ""

    # --user root: act >= 0.2.8x runs steps as the image's default user, which
    # for catthehacker/ubuntu:full-latest is runner (1001). The workspace is
    # mounted at the host path under /root (mode 700), so the GitVersion setup
    # step dies with "Access to the path '/root/CounterStrikeSharp' is denied".
    # build_windows uses an xwin splat mounted at /opt/xwin instead of
    # downloading a fresh one (~630MB) when the host has ~/.xwin.
    local container_opts="--user root"
    # The runner image: act-runner:latest where the host built one (server-ops, ~3 GB, a local
    # image act must not pull), else catthehacker/ubuntu:full-latest (~75 GB).
    local -a runner=(-P ubuntu-latest=catthehacker/ubuntu:full-latest)
    if docker image inspect act-runner:latest >/dev/null 2>&1; then
        runner=(-P ubuntu-latest=act-runner:latest --pull=false)
    fi
    if [ -d "$HOME/.xwin/crt/include" ]; then
        container_opts+=" -v $HOME/.xwin:/opt/xwin:ro"
    fi
    local act_status=0
    "${act_cmd[@]}" workflow_dispatch \
        -W .github/workflows/build-and-publish.yml \
        --input confirm_local="$CONFIRM_LOCAL" \
        "${runner[@]}" \
        --container-options "$container_opts" \
        --artifact-server-path "$artifact_dir" \
        -s GITHUB_TOKEN="$token" || act_status=$?

    # Restore remotes immediately on normal exit + clear the trap
    if [ "${#stashed_remotes[@]}" -gt 0 ]; then
        for i in "${!stashed_remotes[@]}"; do
            git remote add "${stashed_remotes[$i]}" "${stashed_urls[$i]}" 2>/dev/null || true
        done
        if [ -n "${EXIT_RESTORE:-}" ]; then trap "$EXIT_RESTORE" EXIT; else trap - EXIT; fi
        echo "Restored remotes: ${stashed_remotes[*]}"
    fi

    if [ "$act_status" -eq 0 ] && [ -z "$CONFIRM_LOCAL" ]; then
        echo "✅ Build finished, nothing published (--build-only)"
    elif [ "$act_status" -eq 0 ]; then
        echo "✅ Zips uploaded to release $tag"
    else
        echo "⚠️  act run failed. The GitHub release exists; Windows zips will still"
        echo "   be uploaded by the GitHub workflow. Once fixed, append Linux with:"
        echo "      ./create-release.sh --linux-only"
    fi

    ACT_STATUS=$act_status
    rm -rf "$artifact_dir"
    return 0
}

# --linux-only: retry path for when the act half of a release failed. Nothing
# is bumped, committed, tagged or pushed - it only re-runs act against the
# release that already exists. HEAD must sit exactly on the release tag:
# act builds the local working tree and GitVersion derives the zip version
# from HEAD, so one commit past the tag would produce (and try to publish)
# the *next* version. Uncommitted changes are fine - fix the workflow, re-run,
# commit afterwards.
if [ "$LINUX_ONLY" = true ]; then
    HEAD_TAG=$(git tag --points-at HEAD | grep -E '^v[0-9]+\.[0-9]+\.[0-9]+(-beta)?$' | sort -V | tail -n 1 || true)
    if [ -z "$HEAD_TAG" ]; then
        echo "Error: HEAD ($(git rev-parse --short HEAD)) is not on a release tag."
        echo "Check the release out first, e.g.: git checkout $(git describe --tags --abbrev=0 2>/dev/null || echo vX.Y.Z)"
        exit 1
    fi
    if command -v gh &> /dev/null && ! gh release view "$HEAD_TAG" &> /dev/null; then
        echo "Error: no GitHub release exists for $HEAD_TAG - run a normal release instead."
        exit 1
    fi
    # GitVersion (GitHubFlow) only yields the tag's own version when HEAD is
    # on a branch named main. Detached at the tag it reports
    # 1.0.N+1--no-branch-.1, and any other branch name becomes the prerelease
    # label - either way the zips get the wrong version and the upload misses
    # the release. Point local main at the tag for the act run (no working
    # tree change: HEAD is already that commit) and put it back on every exit
    # path. Nothing is pushed.
    ORIG_BRANCH=$(git symbolic-ref -q --short HEAD || true)
    if [ "$ORIG_BRANCH" != "main" ]; then
        ORIG_MAIN=$(git rev-parse --verify -q refs/heads/main || true)
        if [ -n "$ORIG_MAIN" ] && git worktree list --porcelain | grep -qx 'branch refs/heads/main'; then
            echo "Error: main is checked out in another worktree - cannot point it at $HEAD_TAG."
            exit 1
        fi
        git checkout -q -B main HEAD
        if [ -n "$ORIG_MAIN" ]; then
            EXIT_RESTORE="git checkout -q -B main '$ORIG_MAIN' 2>/dev/null || git branch -f main '$ORIG_MAIN'; echo 'Restored main to ${ORIG_MAIN:0:8}';"
        else
            EXIT_RESTORE="git checkout -q --detach && git branch -D main;"
        fi
        trap "$EXIT_RESTORE" EXIT
        echo "Temporarily pointed main at $HEAD_TAG for GitVersion (was ${ORIG_MAIN:0:8})."
    fi

    echo "Re-running local Linux build for $HEAD_TAG..."
    NO_LOCAL=false
    run_local_linux_build "$HEAD_TAG"
    exit "$ACT_STATUS"
fi

# --build-only: the dry run of a release. Builds every package from HEAD with
# act but skips the publish job; the checkout, tags and GitHub stay untouched.
if [ "$BUILD_ONLY" = true ]; then
    NO_LOCAL=false
    CONFIRM_LOCAL=""
    run_local_linux_build "(none)"
    exit "$ACT_STATUS"
fi

echo "Starting automated release process..."

echo "Fetching latest tags from remote..."
git fetch --tags

# Get the highest version tag (ignore non-version tags like backup-* or build-number-*)
LATEST_TAG=$(git tag --list 'v*' | grep -E '^v[0-9]+\.[0-9]+\.[0-9]+(-beta)?$' | sort -V | tail -n 1)
LATEST_TAG=${LATEST_TAG:-v1.0.0}
echo "Latest tag found: $LATEST_TAG"

# Parse version from tag (handling both beta and stable versions)
if [[ $LATEST_TAG =~ ^v([0-9]+)\.([0-9]+)\.([0-9]+)(-beta)?$ ]]; then
    MAJOR=${BASH_REMATCH[1]}
    MINOR=${BASH_REMATCH[2]}
    PATCH=${BASH_REMATCH[3]}
    IS_BETA=${BASH_REMATCH[4]}
else
    echo "Error: Could not parse version from tag $LATEST_TAG"
    echo "Expected format: v1.0.x or v1.0.x-beta (e.g., v1.0.355 or v1.0.356-beta)"
    exit 1
fi

# Determine new version based on beta flag
if [ "$BETA" = true ]; then
    if [ -n "$IS_BETA" ]; then
        # Current is beta, can't create another beta of same version
        echo "Error: Current version $LATEST_TAG is already a beta"
        echo "To release stable version, run without --beta flag"
        exit 1
    fi
    # Create beta of next version
    NEW_PATCH=$((PATCH + 1))
    NEW_TAG="v$MAJOR.$MINOR.$NEW_PATCH-beta"
    RELEASE_TYPE="pre-release (beta)"
else
    if [ -n "$IS_BETA" ]; then
        # Current is beta, promote to stable (same version, remove -beta)
        NEW_PATCH=$PATCH
        NEW_TAG="v$MAJOR.$MINOR.$NEW_PATCH"
        RELEASE_TYPE="stable release (promoted from beta)"
    else
        # Current is stable, create next stable
        NEW_PATCH=$((PATCH + 1))
        NEW_TAG="v$MAJOR.$MINOR.$NEW_PATCH"
        RELEASE_TYPE="stable release"
    fi
fi

echo "New version will be: $NEW_TAG ($RELEASE_TYPE)"

# Handle changelog generation differently for beta promotion
if [ -n "$IS_BETA" ] && [ "$BETA" = false ]; then
    # Promoting beta to stable - update existing changelog entry
    echo "Updating changelog entry from beta to stable..."
    
    # Remove beta warning from changelog
    sed -i "/⚠️ \*\*BETA PRE-RELEASE\*\*/d" CHANGELOG.md
    
    # Update the version tag in changelog (remove -beta suffix)
    sed -i "s/\[$LATEST_TAG\]/[$NEW_TAG]/" CHANGELOG.md
    
    # Update the comparison link if it exists
    sed -i "s/$LATEST_TAG/$NEW_TAG/g" CHANGELOG.md
    
    echo "Changelog updated: $LATEST_TAG -> $NEW_TAG (beta warning removed)"
else
    # Normal changelog generation for new versions
    echo "Generating changelog with git-cliff..."
    npx git-cliff -o CHANGELOG.md -t "$NEW_TAG"
    
    # Add beta indicator to changelog if this is a beta release
    if [ "$BETA" = true ]; then
        # Add beta warning at the top of the new release section
        sed -i "/## \[$NEW_TAG\]/a \\
\\
⚠️ **BETA PRE-RELEASE** - This version is for testing purposes only\\
" CHANGELOG.md
    fi
fi

if ! git diff --quiet CHANGELOG.md; then
    echo "Changelog updated successfully"
    
    git add CHANGELOG.md
    
    # Create appropriate commit message
    if [ "$BETA" = true ]; then
        COMMIT_MSG="release: $NEW_TAG (beta pre-release)"
    else
        if [ -n "$IS_BETA" ]; then
            COMMIT_MSG="release: $NEW_TAG (promoted from beta)"
        else
            COMMIT_MSG="release: $NEW_TAG"
        fi
    fi
    
    echo "Committing changelog with message: $COMMIT_MSG"
    
    if [ "$DRY_RUN" = true ]; then
        git commit -m "$COMMIT_MSG"
        
        echo "Creating tag locally: $NEW_TAG"
        git tag "$NEW_TAG"
        
        echo "DRY-RUN: Would push commit to remote"
        echo "DRY-RUN: Would push tag to remote"
        if [ "$BETA" = true ]; then
            echo "DRY-RUN: Would mark as pre-release on GitHub"
        fi
    else
        git commit -m "$COMMIT_MSG"
        
        echo "Pushing commit to remote..."
        git push origin $(git branch --show-current)
        
        echo "Creating and pushing tag: $NEW_TAG"
        git tag "$NEW_TAG"
        git push origin tag "$NEW_TAG"
        
        if [ "$BETA" = true ]; then
            echo ""
            echo "Creating GitHub pre-release..."
            
            # Check if gh CLI is installed
            if command -v gh &> /dev/null; then
                if gh release create "$NEW_TAG" \
                    --prerelease \
                    --title "$NEW_TAG - Beta Pre-release" \
                    --notes "⚠️ **BETA PRE-RELEASE** - This version is for testing purposes only

## Feedback
Please report any issues or feedback before we promote this to stable release."; then
                    echo "✅ Pre-release created successfully on GitHub!"
                else
                    echo "⚠️ Failed to create pre-release. Please create it manually:"
                    echo "   gh release create $NEW_TAG --prerelease --generate-notes"
                fi
            else
                echo "⚠️ GitHub CLI (gh) not found. Install it to auto-create pre-releases:"
                echo "   https://cli.github.com/"
                echo ""
                echo "Manual steps:"
                echo "1. Go to https://github.com/mrc4tt/CounterStrikeSharp/releases/new"
                echo "2. Select tag: $NEW_TAG"
                echo "3. Check 'Set as a pre-release' checkbox"
                echo "4. Publish release"
            fi
        else
            echo ""
            echo "Creating GitHub release..."
            
            # Check if gh CLI is installed
            if command -v gh &> /dev/null; then
                if gh release create "$NEW_TAG" \
                    --title "$NEW_TAG" \
                    --notes "✅ **STABLE RELEASE**

## Installation
Download the latest stable build from the assets below."; then
                    echo "✅ Release created successfully on GitHub!"
                else
                    echo "⚠️ Failed to create release. Please create it manually:"
                    echo "   gh release create $NEW_TAG --generate-notes"
                fi
            else
                echo "⚠️ GitHub CLI (gh) not found. Skipping automatic release creation."
                echo "   Install it from: https://cli.github.com/"
            fi
        fi

        # act builds Linux, Windows and managed and uploads them to the release.
        run_local_linux_build "$NEW_TAG"
    fi

    echo ""
    echo "=========================================="
    echo "Release $NEW_TAG completed successfully!"
    echo "=========================================="
    echo "Next: eng/rebaseline-apicompat.sh (ApiCompat baseline -> $NEW_TAG), then commit it."
    echo "Summary:"
    echo "   - Previous version: $LATEST_TAG"
    echo "   - New version: $NEW_TAG"
    echo "   - Release type: $RELEASE_TYPE"
    echo "   - Changelog updated: Yes"
    if [ "$DRY_RUN" = true ]; then
        echo "   - Commit pushed: (dry-run)"
        echo "   - Tag created and pushed: (dry-run)"
    else
        echo "   - Commit pushed: Yes"
        echo "   - Tag created and pushed: Yes"
        if [ "$NO_LOCAL" = true ]; then
            echo "   - Linux build: SKIPPED (run act manually to append)"
        else
            echo "   - Linux build: handled locally via act"
        fi
    fi

    if [ "$BETA" = true ]; then
        echo ""
        echo "Next steps:"
        echo "   1. Mark release as pre-release on GitHub"
        echo "   2. Test beta version thoroughly"
        echo "   3. When ready, run: ./create-release.sh (without --beta) to promote to stable"
    fi
elif [ -n "$IS_BETA" ] && [ "$BETA" = false ]; then
    # Promoting beta to stable without changelog changes - just create tag
    echo "No changelog changes needed for beta promotion (same commit)"
    echo "Creating stable tag on the same commit as beta..."
    
    if [ "$DRY_RUN" = true ]; then
        echo "Creating tag locally: $NEW_TAG"
        git tag "$NEW_TAG"
        echo "DRY-RUN: Would push tag to remote"
    else
        echo "Creating and pushing tag: $NEW_TAG"
        git tag "$NEW_TAG"
        git push origin tag "$NEW_TAG"
        
        echo ""
        echo "Creating GitHub release..."
        
        # Check if gh CLI is installed
        if command -v gh &> /dev/null; then
            if gh release create "$NEW_TAG" \
                --title "$NEW_TAG" \
                --notes "✅ **STABLE RELEASE** (promoted from $LATEST_TAG)

## Installation
Download the latest stable build from the assets below."; then
                echo "✅ Release created successfully on GitHub!"
            else
                echo "⚠️ Failed to create release. Please create it manually:"
                echo "   gh release create $NEW_TAG --generate-notes"
            fi
        else
            echo "⚠️ GitHub CLI (gh) not found. Skipping automatic release creation."
            echo "   Install it from: https://cli.github.com/"
        fi

        run_local_linux_build "$NEW_TAG"
    fi

    echo ""
    echo "=========================================="
    echo "Release $NEW_TAG completed successfully!"
    echo "=========================================="
    echo "Next: eng/rebaseline-apicompat.sh (ApiCompat baseline -> $NEW_TAG), then commit it."
    echo "Summary:"
    echo "   - Previous version: $LATEST_TAG (beta)"
    echo "   - New version: $NEW_TAG (stable)"
    echo "   - Release type: $RELEASE_TYPE"
    echo "   - Same commit: Yes"
    if [ "$DRY_RUN" = true ]; then
        echo "   - Tag created and pushed: (dry-run)"
    else
        echo "   - Tag created and pushed: Yes"
        if [ "$NO_LOCAL" = true ]; then
            echo "   - Linux build: SKIPPED (run act manually to append)"
        else
            echo "   - Linux build: handled locally via act"
        fi
    fi
elif [ "$FORCE" = true ]; then
    # No changelog changes, but --force says: tag current HEAD anyway.
    echo "No changelog changes, but --force set - tagging current HEAD as $NEW_TAG"

    if [ "$DRY_RUN" = true ]; then
        echo "Creating tag locally: $NEW_TAG"
        git tag "$NEW_TAG"
        echo "DRY-RUN: Would push tag to remote"
    else
        echo "Creating and pushing tag: $NEW_TAG"
        git tag "$NEW_TAG"
        git push origin tag "$NEW_TAG"

        echo ""
        echo "Creating GitHub release..."

        if command -v gh &> /dev/null; then
            if [ "$BETA" = true ]; then
                if gh release create "$NEW_TAG" \
                    --prerelease \
                    --title "$NEW_TAG - Beta Pre-release" \
                    --notes "⚠️ **BETA PRE-RELEASE** (forced - no new commits since $LATEST_TAG)

## Feedback
Please report any issues or feedback before we promote this to stable release."; then
                    echo "✅ Pre-release created successfully on GitHub!"
                else
                    echo "⚠️ Failed to create pre-release. Please create it manually:"
                    echo "   gh release create $NEW_TAG --prerelease --generate-notes"
                fi
            else
                if gh release create "$NEW_TAG" \
                    --title "$NEW_TAG" \
                    --notes "✅ **STABLE RELEASE** (forced - no new commits since $LATEST_TAG)

## Installation
Download the latest stable build from the assets below."; then
                    echo "✅ Release created successfully on GitHub!"
                else
                    echo "⚠️ Failed to create release. Please create it manually:"
                    echo "   gh release create $NEW_TAG --generate-notes"
                fi
            fi
        else
            echo "⚠️ GitHub CLI (gh) not found. Skipping automatic release creation."
            echo "   Install it from: https://cli.github.com/"
        fi

        run_local_linux_build "$NEW_TAG"
    fi

    echo ""
    echo "=========================================="
    echo "Release $NEW_TAG completed successfully!"
    echo "=========================================="
    echo "Next: eng/rebaseline-apicompat.sh (ApiCompat baseline -> $NEW_TAG), then commit it."
    echo "Summary:"
    echo "   - Previous version: $LATEST_TAG"
    echo "   - New version: $NEW_TAG"
    echo "   - Release type: $RELEASE_TYPE (forced)"
    echo "   - Changelog updated: No (no new commits)"
    if [ "$DRY_RUN" = true ]; then
        echo "   - Tag created and pushed: (dry-run)"
    else
        echo "   - Tag created and pushed: Yes"
        if [ "$NO_LOCAL" = true ]; then
            echo "   - Linux build: SKIPPED (run act manually to append)"
        else
            echo "   - Linux build: handled locally via act"
        fi
    fi
else
    echo "No changes detected in CHANGELOG.md"
    echo "This might indicate that there are no new commits since the last release."
    echo "Use --force / -f to tag current HEAD anyway."
    exit 1
fi
