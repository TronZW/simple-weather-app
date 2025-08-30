import axios from 'axios';
import { WeatherData } from '../types/weather';

const API_BASE_URL = 'http://localhost:5011/api'; // Default HTTPS port for .NET

export const weatherService = {
  async getWeather(city: string): Promise<WeatherData | null> {
    try {
      const response = await axios.get<WeatherData>(`${API_BASE_URL}/weather/${encodeURIComponent(city)}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching weather data:', error);
      return null;
    }
  }
};
