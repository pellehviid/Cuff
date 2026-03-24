namespace Cuff;

public class GaitProcessor
{
    // Tærskelværdier (skal måske finjusteres)
    private const double SwingThreshold = 50.0; 
    private const double HeelStrikeThreshold = 1.4;

    public bool IsInSwing(GaitData data) => Math.Abs(data.GyroY) > SwingThreshold;
    
    public bool IsHeelStrike(GaitData data) => data.AccZ > HeelStrikeThreshold;
}
