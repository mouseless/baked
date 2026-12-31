#!/usr/bin/env bash
# NOTE: .agents/dotnet.md allows no comments in source; after each edit, any comment line added
# under core/ or ui/ is sent back to Claude. The user's `// TODO` review notes are left alone, and
# so is a comment that was already there, moved or indented anew.
cd "$(git -c safe.directory='*' rev-parse --show-toplevel 2>/dev/null || pwd)" || exit 0
pattern='^\s*//(?!/|\s*TODO\b)'
paths=('core/*.cs' 'ui/*.vue' 'ui/*.js' 'ui/*.ts' ':!*/.baked/*')
changes=$(git -c safe.directory='*' diff -U0 HEAD -- "${paths[@]}" 2>/dev/null)
moved=$(grep -P "^-(?!--)" <<< "$changes" | sed 's/^-\s*//' | grep -P "$pattern")
found=$(
  {
    grep -P "^\+(?!\+\+)" <<< "$changes" | sed 's/^+\s*//' | grep -P "$pattern" | grep -vxFf <(printf '%s' "$moved")
    git -c safe.directory='*' ls-files --others --exclude-standard -- "${paths[@]}" | xargs -r -d '\n' grep -HnP "$pattern"
  } 2>/dev/null | head -5
)
[ -z "$found" ] && exit 0
jq -nc --arg r "No comments in source (.agents/dotnet.md): write clean code instead. Remove the ones you added, not the user's: $found" \
  '{decision: "block", reason: $r}'
