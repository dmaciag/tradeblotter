<script setup lang="ts">
import { computed, ref, useId } from 'vue'
import type { Position } from '@/features/positions'

const MAX_SUGGESTIONS = 7

const symbol = defineModel<string>({ required: true })
const props = defineProps<{ positions: Position[] }>()

const id = useId()
const open = ref(false)
const activeIndex = ref(-1)

const suggestions = computed(() => {
  const text = symbol.value.trim().toUpperCase()
  return props.positions
    .filter((position) => position.symbol.toUpperCase().includes(text))
    .sort((a, b) => Math.abs(b.currentNetPosition) - Math.abs(a.currentNetPosition))
    .slice(0, MAX_SUGGESTIONS)
    .map((position) => position.symbol)
})
const showList = computed(() => open.value && suggestions.value.length > 0)

function openList() {
  open.value = true
  activeIndex.value = -1
}

function select(suggestion: string) {
  symbol.value = suggestion
  open.value = false
}

function finish() {
  symbol.value = symbol.value.trim().toUpperCase()
  open.value = false
}

function move(step: number) {
  if (!showList.value) {
    openList()
    return
  }
  const count = suggestions.value.length
  activeIndex.value = activeIndex.value < 0 && step < 0 ? count - 1 : (activeIndex.value + step + count) % count
}

function onEnter(event: KeyboardEvent) {
  const suggestion = suggestions.value[activeIndex.value]
  if (!showList.value || !suggestion) return
  event.preventDefault()
  select(suggestion)
}

function onEscape(event: KeyboardEvent) {
  if (!showList.value) return
  event.preventDefault()
  open.value = false
}
</script>

<template>
  <div class="field">
    <label :for="id">Symbol</label>
    <input
      :id="id"
      v-model="symbol"
      required
      pattern=".*\S.*"
      autocomplete="off"
      placeholder="e.g. AAPL"
      role="combobox"
      aria-autocomplete="list"
      :aria-expanded="showList"
      :aria-controls="`${id}-list`"
      :aria-activedescendant="showList && activeIndex >= 0 ? `${id}-${activeIndex}` : undefined"
      @input="openList"
      @click="openList"
      @blur="finish"
      @keydown.down.prevent="move(1)"
      @keydown.up.prevent="move(-1)"
      @keydown.enter="onEnter"
      @keydown.esc="onEscape"
    />
    <ul v-if="showList" :id="`${id}-list`" class="suggestions" role="listbox">
      <li
        v-for="(suggestion, index) in suggestions"
        :id="`${id}-${index}`"
        :key="suggestion"
        role="option"
        :aria-selected="index === activeIndex"
        :class="{ active: index === activeIndex }"
        @mousedown.prevent="select(suggestion)"
        @mousemove="activeIndex = index"
      >
        {{ suggestion }}
      </li>
    </ul>
  </div>
</template>

<style scoped>
.field {
  position: relative;
  display: flex;
  flex-direction: column;
  gap: 4px;
  margin-bottom: 12px;
  font-size: 14px;
}

input {
  padding: 8px;
  font: inherit;
  color: inherit;
  background: #132752;
  border: 1px solid #2f4a7c;
  border-radius: 4px;
}

.suggestions {
  position: absolute;
  top: calc(100% + 4px);
  right: 0;
  left: 0;
  z-index: 1;
  margin: 0;
  padding: 4px;
  list-style: none;
  background: #1e3a6e;
  border: 1px solid #2f4a7c;
  border-radius: 4px;
  box-shadow: 0 10px 20px rgba(0, 0, 0, 0.4);
}

li {
  padding: 6px 8px;
  border-radius: 4px;
  cursor: pointer;
}

li.active {
  background: #2d60b5;
}
</style>
