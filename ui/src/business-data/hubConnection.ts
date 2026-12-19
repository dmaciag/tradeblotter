import { HttpTransportType, HubConnectionBuilder, type HubConnection } from '@microsoft/signalr'

export function createHubConnection<T extends unknown[]>(
  url: string,
  eventName: string,
  onEvent: (...args: T) => void,
): HubConnection {
  const connection = new HubConnectionBuilder().withUrl(url, { transport: HttpTransportType.WebSockets }).build()
  connection.on(eventName, (...args) => onEvent(...(args as T)))
  return connection
}
