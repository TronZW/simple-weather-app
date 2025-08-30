# 🌤️ Modern Weather App

A beautiful, modern weather application with a sleek black and white design. Built with React frontend and .NET Core backend, featuring real-time weather data from OpenWeatherMap API.

![Weather App Preview](https://via.placeholder.com/800x400/1a1a1a/ffffff?text=Modern+Weather+App)

## ✨ Features

- **🎨 Modern Black & White UI**: Sleek, professional design with glassmorphism effects
- **🌍 Real-time Weather Data**: Powered by OpenWeatherMap API
- **📱 Responsive Design**: Works perfectly on desktop and mobile devices
- **🎭 Enhanced Weather Icons**: Large, animated icons with special effects
- **⚡ Fast & Smooth**: Optimized performance with smooth animations
- **🔍 Smart Search**: Easy city search with real-time results
- **📊 Detailed Weather Info**: Temperature, humidity, wind speed, pressure, and more

## 🚀 Tech Stack

### Frontend
- **React 18** with TypeScript
- **Modern CSS** with glassmorphism design
- **Axios** for API calls
- **Responsive design** with mobile-first approach

### Backend
- **.NET Core 8** Web API
- **OpenWeatherMap API** integration
- **CORS enabled** for cross-origin requests
- **Swagger documentation** included

## 🛠️ Installation & Setup

### Prerequisites
- Node.js (v16 or higher)
- .NET Core 8 SDK
- OpenWeatherMap API key

### Backend Setup

1. Navigate to the backend directory:
   ```bash
   cd backend/WeatherApi
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Update the API key in `appsettings.json`:
   ```json
   {
     "OpenWeatherMap": {
       "ApiKey": "your_api_key_here"
     }
   }
   ```

4. Run the backend:
   ```bash
   dotnet run
   ```

The API will be available at `http://localhost:5011`

### Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd frontend/weather-frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm start
   ```

The app will be available at `http://localhost:3000`

## 📖 API Documentation

Once the backend is running, visit `http://localhost:5011/swagger` for interactive API documentation.

### Available Endpoints

- `GET /api/weather/{city}` - Get weather data for a specific city
- `POST /api/weather` - Get weather data using JSON request body

### Example Response
```json
{
  "city": "London",
  "country": "GB",
  "temperature": 15.2,
  "feelsLike": 14.8,
  "description": "partly cloudy",
  "icon": "02d",
  "humidity": 65,
  "windSpeed": 3.5,
  "pressure": 1013,
  "dateTime": "2024-01-15T10:30:00.000Z"
}
```

## 🎨 Design Features

- **Glassmorphism Effects**: Frosted glass cards with backdrop blur
- **Smooth Animations**: Floating weather icons and hover effects
- **Modern Typography**: Clean, readable fonts with proper hierarchy
- **Dark Theme**: Professional black and white color scheme
- **Enhanced Icons**: Large weather icons with glow effects and animations

## 🌐 Browser Support

- Chrome (recommended)
- Firefox
- Safari
- Edge

## 📱 Mobile Support

The app is fully responsive and works great on:
- iOS Safari
- Android Chrome
- Mobile browsers

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [OpenWeatherMap](https://openweathermap.org/) for weather data API
- [React](https://reactjs.org/) for the amazing frontend framework
- [.NET Core](https://dotnet.microsoft.com/) for the robust backend framework

## 📧 Contact

For questions or suggestions, please open an issue on GitHub.

---

Made with ❤️ and modern web technologies