import { markRaw } from 'vue'
import { toast } from 'vue-sonner'
import { ApiError } from '../business-data/apiClient'
import ErrorToast from '../components/ErrorToast.vue'

const component = markRaw(ErrorToast)

// The toast currently open for each key. vue-sonner removes a dismissed toast a moment later, by id,
// which would also remove a new toast reusing that id. So an id is never reused after a dismissal.
const openToasts = new Map<string, string | number>()

// Showing the same key again updates its open toast instead of stacking another one.
// Errors stay until dismissed, so there is time to expand and copy them.
export function showError(error: unknown, options: { key: string; title: string }) {
  const message = error instanceof Error ? error.message : String(error)
  const id = toast.custom(component, {
    id: openToasts.get(options.key),
    duration: Infinity,
    componentProps: {
      title: error instanceof ApiError ? error.title : options.title,
      message,
      details: error instanceof ApiError ? error.details : ((error instanceof Error && error.stack) || message),
    },
    onDismiss: (dismissed) => {
      if (openToasts.get(options.key) === dismissed.id) openToasts.delete(options.key)
    },
  })
  openToasts.set(options.key, id)
}

export function dismissError(key: string) {
  const id = openToasts.get(key)
  if (id === undefined) return
  openToasts.delete(key)
  toast.dismiss(id)
}
