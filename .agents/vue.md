# Vue

Reusable as-is across Vue/Nuxt repos; general rules live in
[.agents/generic.md](generic.md).

## Code style

ESLint (`@nuxt/eslint`, with the project's `eslint.config.mjs`) is the layout
authority; never hand-format against it. Its rules that differ from habit:
double quotes, semicolons, no trailing commas, 2-space indent, no space after
`if`/`for`/`while` (`if(x)`), none before a function's parentheses
(`function()`), and arrow parentheses only when needed (`x => x.id`).

- A single-file component puts `<template>` first, then `<script setup>`, in
  plain JavaScript with the Composition API.
- Props are declared in object form and destructured in place:
  `const { schema, data } = defineProps({ data: { type: null, required: true }
  })`.
- Derived state is a `computed`, never a watcher writing to a `ref`.
- A composable is `composables/useXxx.js`, a default-exported function returning
  an object of its functions and state: `const { truncate } = useFormat();`.
- Nuxt auto-imports the app's own components and composables; a library's
  components (`primevue`) are imported by name.
- Styling is Tailwind classes in the template. A PrimeVue component is styled
  through its `pt` (pass-through) prop, with `!` to win over the theme
  (`h-6!`). A long class list spans lines, one line per breakpoint group.
