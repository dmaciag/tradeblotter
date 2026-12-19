import js from '@eslint/js'
import pluginVue from 'eslint-plugin-vue'
import tseslint from 'typescript-eslint'

const DEEP_FEATURE_IMPORT = {
  regex: '^@/features/[^/]+/.+',
  message: "Import a feature only through its index.ts, for example '@/features/positions'.",
}
const APP_IMPORT = {
  regex: '^@/app(/|$)',
  message: 'Only the app folder may import from app.',
}
const FEATURE_IMPORT = {
  regex: '^@/features(/|$)',
  message: 'Shared code must not depend on a feature.',
}
const CLIMBING_IMPORT = {
  regex: '^\\.\\./\\.\\./',
  message: "Do not climb out of this folder. Use an '@/' import instead.",
}

const PARENT_IMPORT = {
  regex: '^\\.\\./',
  message: CLIMBING_IMPORT.message,
}

const restrictImports = (...patterns) => ({
  'no-restricted-imports': ['error', { patterns }],
})

export default tseslint.config(
  { ignores: ['dist/**', 'node_modules/**'] },
  js.configs.recommended,
  ...tseslint.configs.recommended,
  ...pluginVue.configs['flat/essential'],
  {
    files: ['**/*.{ts,vue}'],
    languageOptions: { parserOptions: { parser: tseslint.parser } },
    rules: { 'no-undef': 'off' },
  },
  { files: ['src/app/**'], rules: restrictImports(DEEP_FEATURE_IMPORT, CLIMBING_IMPORT) },
  { files: ['src/app/*'], rules: restrictImports(DEEP_FEATURE_IMPORT, PARENT_IMPORT) },
  { files: ['src/features/**'], rules: restrictImports(DEEP_FEATURE_IMPORT, APP_IMPORT, CLIMBING_IMPORT) },
  { files: ['src/features/*/*'], rules: restrictImports(DEEP_FEATURE_IMPORT, APP_IMPORT, PARENT_IMPORT) },
  { files: ['src/shared/**'], rules: restrictImports(FEATURE_IMPORT, APP_IMPORT, CLIMBING_IMPORT) },
)
