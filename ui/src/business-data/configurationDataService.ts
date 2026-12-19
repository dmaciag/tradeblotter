import { request } from './apiClient'

const CONFIGURATION_URL = '/api/configuration'

export const configurationDataService = {
  async getValue(key: string): Promise<string> {
    const response = await request(`${CONFIGURATION_URL}/${encodeURIComponent(key)}`, `Failed to load setting ${key}`)
    return response.text()
  },
}
