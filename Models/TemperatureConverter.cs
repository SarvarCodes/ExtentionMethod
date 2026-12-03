using System;

static class TemperatureConverter
{
    // Celsius dan Fahrenheit ga
    public static double CelsiusToFahrenheit(double celsius)
    {
        return celsius * 9 / 5 + 32;
    }

    // Fahrenheit dan Celsius ga
    public static double FahrenheitToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) * 5 / 9;
    }

    // Celsius dan Kelvin ga
    public static double CelsiusToKelvin(double celsius)
    {
        return celsius + 273.15;
    }
}