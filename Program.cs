using Cuff;

var driver = new Mpu6050Driver();
var processor = new GaitProcessor();
var fes = new FesController(18); // Vi bruger f.eks. GPIO 18

Console.WriteLine("Cuff FES System Kører...");

while (true)
{
    var data = driver.ReadSample();
    bool shouldStimulate = processor.IsInSwing(data);
    
    fes.SetStimulation(shouldStimulate);

    Console.SetCursorPosition(0, 2);
    Console.WriteLine($"Vinkel: {data.Pitch,6:F1}° | Sving: {data.GyroY,6:F1}°/s");
    Console.WriteLine($"FES Status: {(shouldStimulate ? "AKTIV  " : "PAUSE  ")}");
    
    Thread.Sleep(50);
}
