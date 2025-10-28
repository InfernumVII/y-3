using System;
using System.ComponentModel.DataAnnotations;

public class MeteorologicalData
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Display(Name = "Observation Date and Time")]
    public DateTime ObservationDateTime { get; set; }

    [Required]
    [Display(Name = "Temperature (°C)")]
    public double TemperatureC { get; set; }

    [Required]
    [Display(Name = "Pressure (hPa)")]
    public double PressureHpa { get; set; }

    [Display(Name = "Rainfall (mm)")]
    public double RainfallMm { get; set; }

    [Display(Name = "Snowfall (cm)")]
    public double SnowfallCm { get; set; }

    public override string ToString()
    {
        return $"[{ObservationDateTime.ToLocalTime():yyyy-MM-dd HH:mm}] - Temp: {TemperatureC}°C, Pressure: {PressureHpa} hPa, Rain: {RainfallMm} mm, Snow: {SnowfallCm} cm";
    }
}