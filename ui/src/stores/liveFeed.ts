import { HubConnectionState, type HubConnection } from '@microsoft/signalr'
import { ref } from 'vue'
import { configurationDataService } from '../business-data/configurationDataService'
import { dismissError, showError } from '../toast/errorToast'

export type ConnectionStatus = 'off' | 'connecting' | 'connected' | 'reconnecting'

interface LiveFeedOptions<TItem, TUpdate> {
  name: string
  createConnection: (onUpdate: (update: TUpdate) => void) => HubConnection
  load: () => Promise<TItem[]>
  applyLoaded: (items: TItem[]) => void
  applyUpdate: (update: TUpdate) => void
}

const RECONNECT_SECONDS_KEY = 'WebSocketReconnectSeconds'
const DEFAULT_RECONNECT_SECONDS = 5

export function createLiveFeed<TItem, TUpdate>(options: LiveFeedOptions<TItem, TUpdate>) {
  const status = ref<ConnectionStatus>('off')
  const loading = ref(true)
  const error = ref('')

  let connection: HubConnection | null = null
  let reconnectTimer: ReturnType<typeof setTimeout> | undefined
  let reconnectSeconds: number | null = null
  let bufferedUpdates: TUpdate[] | null = null
  let session = 0

  const toastKey = `live-feed-${options.name}`
  let reportedError = ''

  // Reconnecting retries every few seconds, so only show a toast when the error changes.
  // That way a dismissed toast does not keep coming back.
  function report(e: unknown, title: string) {
    const message = e instanceof Error ? e.message : String(e)
    if (message === reportedError) return
    reportedError = message
    showError(e, { key: toastKey, title })
  }

  function clearReport() {
    reportedError = ''
    dismissError(toastKey)
  }

  function receive(update: TUpdate) {
    if (bufferedUpdates) {
      bufferedUpdates.push(update)
      return
    }
    options.applyUpdate(update)
  }

  async function load(currentSession: number) {
    try {
      const items = await options.load()
      if (currentSession !== session) return false

      options.applyLoaded(items)
      bufferedUpdates?.forEach(options.applyUpdate)
      error.value = ''
      return true
    } catch (e) {
      if (currentSession === session) {
        error.value = e instanceof Error ? e.message : 'Failed to load'
        report(e, `Failed to load ${options.name}`)
      }
      return false
    } finally {
      if (currentSession === session) {
        bufferedUpdates = null
        loading.value = false
      }
    }
  }

  async function loadReconnectSeconds() {
    if (reconnectSeconds !== null) return
    try {
      const seconds = Number(await configurationDataService.getValue(RECONNECT_SECONDS_KEY))
      reconnectSeconds = seconds > 0 ? seconds : DEFAULT_RECONNECT_SECONDS
    } catch {
      reconnectSeconds = null
    }
  }

  function scheduleReconnect() {
    status.value = 'reconnecting'
    clearTimeout(reconnectTimer)
    reconnectTimer = setTimeout(connect, (reconnectSeconds ?? DEFAULT_RECONNECT_SECONDS) * 1000)
  }

  async function connect() {
    const currentSession = ++session
    bufferedUpdates = []

    const hub = options.createConnection((update) => {
      if (currentSession === session) receive(update)
    })
    connection = hub
    hub.onclose(() => {
      if (currentSession === session) scheduleReconnect()
    })

    let startError: unknown
    const started = await hub.start().then(
      () => true,
      (e) => {
        startError = e
        return false
      },
    )
    if (currentSession !== session) return

    const [loaded] = await Promise.all([load(currentSession), loadReconnectSeconds()])
    if (currentSession !== session) return

    if (started && loaded && hub.state === HubConnectionState.Connected) {
      status.value = 'connected'
      clearReport()
      return
    }
    // A failed load has already been reported.
    if (loaded && !started) report(startError, `Live updates for ${options.name} are unavailable`)
    scheduleReconnect()
    await hub.stop()
  }

  async function disconnect() {
    session++
    clearTimeout(reconnectTimer)
    bufferedUpdates = null
    status.value = 'off'
    clearReport()
    const hub = connection
    connection = null
    await hub?.stop()
  }

  async function open() {
    status.value = 'connecting'
    await connect()
  }

  return { status, loading, error, open, disconnect }
}
