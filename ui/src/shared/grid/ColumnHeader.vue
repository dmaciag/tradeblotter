<script setup lang="ts">
import type { IHeaderParams, SortDirection } from 'ag-grid-community'
import { onBeforeUnmount, ref, useTemplateRef } from 'vue'

// AG Grid passes the column and its actions as `params`.
const props = defineProps<{ params: IHeaderParams }>()

const column = props.params.column
const button = useTemplateRef('button')
const menu = useTemplateRef('menu')
const hasMenu = props.params.enableSorting || column.isFilterAllowed()

const sort = ref(column.getSort())
const filtered = ref(column.isFilterActive())
function sync() {
  sort.value = column.getSort()
  filtered.value = column.isFilterActive()
}
column.addEventListener('sortChanged', sync)
column.addEventListener('filterActiveChanged', sync)
onBeforeUnmount(() => {
  column.removeEventListener('sortChanged', sync)
  column.removeEventListener('filterActiveChanged', sync)
})

// A popover draws above the grid, so the header cell cannot clip it.
function openMenu() {
  const { bottom, left } = button.value!.getBoundingClientRect()
  menu.value!.style.top = `${bottom + 4}px`
  menu.value!.style.left = `${Math.min(left, window.innerWidth - 180)}px`
  menu.value!.togglePopover()
}

function applySort(direction: SortDirection) {
  menu.value!.hidePopover()
  props.params.setSort(direction)
}

function openFilter() {
  menu.value!.hidePopover()
  // Wait for this click to finish, or it would close the filter straight away.
  setTimeout(() => props.params.showFilter(button.value!))
}
</script>

<template>
  <div class="column-header">
    <span @click="params.enableSorting && params.progressSort()">
      {{ params.displayName }}
      <template v-if="sort">{{ sort === 'asc' ? '↑' : '↓' }}</template>
    </span>
    <template v-if="hasMenu">
      <button
        ref="button"
        type="button"
        class="column-header__button"
        :class="{ active: filtered }"
        :aria-label="`Sort or filter ${params.displayName}`"
        @click="openMenu"
      >
        <span class="ag-icon ag-icon-filter" />
      </button>
      <div ref="menu" popover class="column-menu">
        <template v-if="params.enableSorting">
          <button type="button" @click="applySort('asc')">↑ Sort ascending</button>
          <button type="button" @click="applySort('desc')">↓ Sort descending</button>
          <button v-if="sort" type="button" @click="applySort(null)">Clear sort</button>
        </template>
        <button v-if="column.isFilterAllowed()" type="button" @click="openFilter">Filter…</button>
      </div>
    </template>
  </div>
</template>

<!-- Not scoped: AG Grid mounts this component without the scoped-style attribute. -->
<style>
.column-header {
  display: flex;
  flex: 1;
  justify-content: center;
  align-items: center;
  gap: 4px;
  cursor: pointer;
}

.column-header__button {
  display: flex;
  padding: 2px;
  color: inherit;
  background: none;
  border: 0;
  border-radius: 4px;
  cursor: pointer;
}

.column-header__button:hover,
.column-header__button.active {
  color: #60a5fa;
  background: rgba(255, 255, 255, 0.08);
}

.column-menu {
  position: fixed;
  margin: 0;
  padding: 4px;
  width: 170px;
  color: #e6edfb;
  background: #0b1a3a;
  border: 1px solid #2f4a7c;
  border-radius: 6px;
}

.column-menu button {
  display: block;
  width: 100%;
  padding: 6px 10px;
  font: inherit;
  font-size: 14px;
  text-align: left;
  color: inherit;
  background: none;
  border: 0;
  border-radius: 4px;
  cursor: pointer;
}

.column-menu button:hover {
  background: #1e3a6e;
}
</style>
