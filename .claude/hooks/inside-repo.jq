$ENV.CLAUDE_PROJECT_DIR as $root
| ($root | sub("/[^/]+$"; "")) as $parent
| [$root, $parent + "/ctt"] as $allowed
| [
    (.tool_input.file_path // empty),
    (.tool_input.path // empty),
    ((.tool_input.command // "") | [scan("(?:^|[\\s'\"=:(])((?:/|~)[^\\s'\";)]*)")] | .[][])
  ]
| map(
    . as $path
    | select($path | test("^(~|/(home|root|etc|usr|var|opt|srv|mnt|tmp)(/|$))"))
    | select($path | test("^/tmp/claude-[0-9]+/") | not)
    | select($path | test("^(~|/home/claudeuser)/\\.(claude/projects|nuget/packages|cache/baked)(/|$)") | not)
    | select(any($allowed[]; . as $a | $path == $a or ($path | startswith($a + "/"))) | not)
  )
| length > 0
