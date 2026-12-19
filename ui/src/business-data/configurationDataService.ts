const CONFIGURATION_URL = '/api/configuration'

export const configurationDataService = {
  async getValue(key: string): Promise<string> {
    const response = await fetch(`${CONFIGURATION_URL}/${encodeURIComponent(key)}`)
    if (!response.ok) {
      throw new Error(`Failed to load configuration ${key} (HTTP ${response.status})`)
    }
    return response.text()
  },
}
