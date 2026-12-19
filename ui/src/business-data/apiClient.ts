// title says what failed, message says why, details is the full response for the expanded toast.
export class ApiError extends Error {
  readonly title: string
  readonly details: string

  constructor(title: string, message: string, details: string) {
    super(message)
    this.title = title
    this.details = details
  }
}

const UNREACHABLE = 'Could not reach the API. Check that the backend is running.'

// The API sends { message }. ASP.NET validation errors send { title, errors } instead.
function readMessage(body: string): string | undefined {
  try {
    const json = JSON.parse(body)
    const validationErrors = Object.values(json.errors ?? {}).flat().join(' ')
    return json.message || validationErrors || json.title
  } catch {
    return undefined
  }
}

// Every API call goes through here, so every failure carries the API's own explanation.
export async function request(url: string, failureTitle: string, init?: RequestInit): Promise<Response> {
  const call = `${init?.method ?? 'GET'} ${url}`

  let response: Response
  try {
    response = await fetch(url, init)
  } catch (e) {
    throw new ApiError(failureTitle, UNREACHABLE, `${call}\n\n${e instanceof Error ? (e.stack ?? e.message) : e}`)
  }
  if (response.ok) return response

  const status = `HTTP ${response.status} ${response.statusText}`.trim()
  const body = await response.text()
  // 502 to 504, or an error with no body, comes from the proxy rather than the API.
  const unreachable = !body || (response.status >= 502 && response.status <= 504)
  const message = readMessage(body) ?? (unreachable ? UNREACHABLE : `The API returned an error (${status}).`)
  throw new ApiError(failureTitle, message, `${call}\n${status}\n\n${body || '(empty response)'}`)
}
