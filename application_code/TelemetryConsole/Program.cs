// Input
// Node Identifier
Console.Write("Insert Node Identifier: ");
string? node_ID = Console.ReadLine();
if(string.IsNullOrWhiteSpace(node_ID))
{
    Console.WriteLine("Please enter valid input.");
    return;
}
// Measured Motor Temperature in °C
Console.WriteLine("Enter Measured Motor Temperature in °C: ");
string? rawMotorTemp = Console.ReadLine();

if (!decimal.TryParse(rawMotorTemp, out decimal MotorTemp))
{
    Console.WriteLine($"'{rawMotorTemp}' is not a valid decimal number.");
    return;
}
if ((MotorTemp < -20) || (MotorTemp > 150))
{
    Console.WriteLine($"{rawMotorTemp} falls outside the -20.0-150.0 physical sensor bounds!");
    return;
}

// Sensor Supply Voltage in Volts
Console.WriteLine("Enter Sensor Supply Voltage in Volts: ");
string? rawSupplyVolt = Console.ReadLine();

if (!decimal.TryParse(rawSupplyVolt, out decimal supplyVolt))
{
    Console.WriteLine($"'{rawSupplyVolt}' is not a valid decimal number.");
    return;
}
if ((supplyVolt < 0.0m) || (supplyVolt > 12.0m))
{
    Console.WriteLine($"{supplyVolt} falls outside the 0.0-12.0 physical sensor bounds!");
    return;
}

// Estimated Downtime Cost per Hour in ZAR
Console.WriteLine("Enter Estimated Downtime Cost per Hour in ZAR: ");
string? rawDowntimeCost = Console.ReadLine();

if (!decimal.TryParse(rawDowntimeCost, out decimal DowntimeCost))
{
    Console.WriteLine($"'{rawDowntimeCost}' is not a valid decimal number.");
    return;
}
if ((DowntimeCost < 0.0m))
{
    Console.WriteLine($"Financial currency can't be negative!");
    return;
}

// Process
// Diagnostic Classification Logic
// Power Integrity Check
string thermal_Status = "";
string power_Status = "Power OK";
string action = "";
if((supplyVolt < 3.0m) || (supplyVolt > 3.6m))
{
    power_Status = "POWER FAULT";
}

// Thermal Severity Classification
if(MotorTemp < 60.0m)
{
    thermal_Status = "NORMAL";
}
else if((MotorTemp >= 60.0m) && (MotorTemp < 80.0m))
{
    thermal_Status = "WARNING";
    action = "Schedule preventive inspection";
}
else
{
    thermal_Status = "CRITICAL";
    action = "Immediate emergency shutdown required";
}

// Compound Escalation
if((power_Status == "POWER FAULT") && (thermal_Status == "CRITICAL"))
{
    thermal_Status = "EMERGENCY — SENSOR & THERMAL COMPROMISE";
}

// Financial Risk Output
decimal cost = 0.0m;
if(thermal_Status == "NORMAL")
{
    cost = 0.00m;
}
else if (thermal_Status == "WARNING")
{
    cost = 2 * DowntimeCost;
}
else if((thermal_Status == "CRITICAL") || (thermal_Status == "EMERGENCY — SENSOR & THERMAL COMPROMISE"))
{
    cost = 8 * DowntimeCost;
}

// Diagnostic Report
Console.WriteLine($"\nDiagnostic Report\nNode ID: {node_ID}\nTemeperature: {MotorTemp:F1}°C\nVoltage: {supplyVolt:F2}V\nThermal Status: {thermal_Status}\nPower Status: {power_Status}\nFinal Action Recommendation: {action}\nFinancial Risk: R{cost:F2}");