import { computed, onBeforeUnmount, onMounted, shallowRef, type ShallowRef } from 'vue'

// An open <dialog> makes everything outside it unclickable, so toasts are shown inside the topmost one.
const openDialogs = shallowRef<HTMLElement[]>([])

export const toastHost = computed(() => openDialogs.value.at(-1) ?? document.body)

export function useToastHost(dialog: Readonly<ShallowRef<HTMLElement | null>>) {
  let element: HTMLElement | null = null
  onMounted(() => {
    element = dialog.value
    if (element) openDialogs.value = [...openDialogs.value, element]
  })
  onBeforeUnmount(() => {
    openDialogs.value = openDialogs.value.filter((open) => open !== element)
  })
}
