import React, { useState } from 'react';
import SearchBar from './components/SearchBar';
import WeatherCard from './components/WeatherCard';
import { WeatherData } from './types/weather';
import { weatherService } from './services/weatherService';
import './App.css';

function App() {
  const [weather, setWeather] = useState<WeatherData | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleSearch = async (city: string) => {
    setLoading(true);
    setError(null);
    
    try {
      const weatherData = await weatherService.getWeather(city);
      if (weatherData) {
        setWeather(weatherData);
      } else {
        setError(`Weather data not found for "${city}". Please check the city name and try again.`);
        setWeather(null);
      }
    } catch (err) {
      setError('Failed to fetch weather data. Please try again later.');
      setWeather(null);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="App">
      <header className="App-header">
        <h1>Weather App</h1>
        <p>Get real-time weather information for any city</p>
      </header>
      
      <main className="App-main">
        <SearchBar onSearch={handleSearch} loading={loading} />
        
        {loading && (
          <div className="loading-container">
            <div className="loading-spinner">
              <div className="spinner-ring"></div>
              <div className="spinner-ring"></div>
              <div className="spinner-ring"></div>
            </div>
            <p className="loading-text">Fetching weather data...</p>
          </div>
        )}
        
        {error && !loading && (
          <div className="error-message">
            {error}
          </div>
        )}
        
        {weather && !loading && (
          <WeatherCard weather={weather} />
        )}
        
        {!weather && !error && !loading && (
          <div className="welcome-message">
            <p>Enter a city name to get started!</p>
          </div>
        )}
      </main>
    </div>
  );
}

export default App;
