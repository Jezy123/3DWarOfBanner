using UnityEngine;

public class CicloDiaNoche : MonoBehaviour
{
    public Transform sol;

    private float solX;

    void Update()
    {
        if (TiempoJuego.Instance == null) return;

        float porcentajeDelDia = TiempoJuego.Instance.Timer / TiempoJuego.Instance.segundosReales;
        float horaDelDia = porcentajeDelDia * 24f;

        RotacionSol(horaDelDia);
    }

    void RotacionSol(float hora)
    {
        solX = 15 * hora; // 360 grados / 24 horas = 15

        sol.localEulerAngles = new Vector3(solX, 0, 0);

        Light luz = sol.GetComponent<Light>();

        // Puedes mejorar esto con transiciones más suaves usando curvas si quieres
        if (hora > 12)
        {
            luz.intensity = 0;
        }
        else
        {
            luz.intensity = 1;
        }
    }
}
