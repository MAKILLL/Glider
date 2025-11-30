using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    [SerializeField] private GameObject _planeObject;

    [SerializeField] private TextMeshProUGUI _telemetryText;

    private Gilder[] _wings;
    private JetEngine _engine;
    private Rigidbody _rb;

    private void Start()
    {
        _wings = _planeObject.GetComponents<Gilder>();
        _engine = _planeObject.GetComponent<JetEngine>();
        _rb = _planeObject.GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (_wings == null || _wings.Length == 0 || _telemetryText == null) return;

        float totalLift = 0f;
        float totalDrag = 0f;
        float avgAlpha = 0f;
        float avgCl = 0f;
        float avgCd = 0f;

        foreach (var wing in _wings)
        {
            totalLift += wing.LiftN;
            totalDrag += wing.DragN;

            avgAlpha += wing.AlphaDeg;
            avgCl += wing.Cl;
            avgCd += wing.Cd;
        }

        if (_wings.Length > 0)
        {
            avgAlpha /= _wings.Length;
            avgCl /= _wings.Length;
            avgCd /= _wings.Length;
        }

        float speedKmH = _wings[0].SpeedKmH;
        float altitude = _wings[0].Altitude;
        float vertSpeed = _wings[0].VerticalSpeed;

        string text =
            $"<b><color=#B22222>ПОЛЁТНЫЕ ДАННЫЕ</color></b>\n" +
            $"СКОРОСТЬ:   {speedKmH:000} км/ч\n" +
            $"ВЫСОТА:     {altitude:0000} м\n" +
            $"ВЕРТ. СК.:  {vertSpeed:+0.0;-0.0} м/с\n\n" +

            $"<b><color=#B22222>АЭРОДИНАМИКА</color></b>\n" +
            $"Наклон (ср.): {_planeObject.transform.rotation.eulerAngles.x:0.0}°\n" +
            $"Угол атаки: { avgAlpha: 0.0}°\n" +
            $"Коэф. Под.:   {avgCl:0.00}\n" +
            $"Коэф. Сопр.:   {avgCd:0.000}\n" +
            $"Общ. Под. Сила: {totalLift:0} N\n" +
            $"Общ. Сопр.: {totalDrag:0} N\n\n";

        if (_engine != null)
        {
            string abColor = _engine._afterBurner ? "green" : "grey";
            string abText = _engine._afterBurner ? "ВКЛ" : "ВЫКЛ";

            text += $"<b><color=#B22222>ДВИГАТЕЛЬ</color></b>\n" +
                    $"Тяга:       {_engine._throttle01 * 100:0}%\n" +
                    $"Режим форсажа:     <color={abColor}>{abText}</color>\n" +
                    $"Сила:       {_engine._lastAppliedThrust:0} N";
        }

        _telemetryText.text = text;
    }
}