using System.Device.I2c;

namespace Cuff;

public class Mpu6050Driver
{
    private readonly I2cDevice _device;

    public Mpu6050Driver(int address = 0x68)
    {
        var settings = new I2cConnectionSettings(1, address);
        _device = I2cDevice.Create(settings);
        _device.Write(new byte[] { 0x6B, 0x00 }); // Væk sensoren
    }

    public GaitData ReadSample()
    {
        _device.WriteByte(0x3B);
        byte[] data = new byte[14];
        _device.Read(data);

        short rawAccX = (short)(data[0] << 8 | data[1]);
        short rawAccY = (short)(data[2] << 8 | data[3]);
        short rawAccZ = (short)(data[4] << 8 | data[5]);
        short rawGyroY = (short)(data[10] << 8 | data[11]);

        return new GaitData
        {
            Pitch = Math.Atan2(-(rawAccX / 16384.0), Math.Sqrt(Math.Pow(rawAccY / 16384.0, 2) + Math.Pow(rawAccZ / 16384.0, 2))) * (180.0 / Math.PI),
            Roll = Math.Atan2(rawAccY / 16384.0, rawAccZ / 16384.0) * (180.0 / Math.PI),
            AccZ = rawAccZ / 16384.0,
            GyroY = rawGyroY / 131.0,
            Timestamp = DateTime.Now
        };
    }
}
