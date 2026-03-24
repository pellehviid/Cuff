using System.Device.Gpio;

namespace Cuff;

public class FesController
{
    private readonly int _pin;
    private readonly GpioController _controller;

    public FesController(int gpioPin = 18)
    {
        _pin = gpioPin;
        _controller = new GpioController();
        _controller.OpenPin(_pin, PinMode.Output);
    }

    public void SetStimulation(bool active)
    {
        _controller.Write(_pin, active ? PinValue.High : PinValue.Low);
    }
}
