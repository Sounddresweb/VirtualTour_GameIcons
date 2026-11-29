using UnityEngine;

/// <summary>
/// Panel de información adaptable: en horizontal queda abierto; en vertical empieza cerrado
/// y se abre con el botón "Info". Poner en un objeto vacío (por ejemplo, InfoManager).
/// </summary>
public class InfoPanelToggle : MonoBehaviour
{
    [Tooltip("Panel con la información del personaje.")]
    [SerializeField] private GameObject panel;

    [Tooltip("Botón 'Info' que abre el panel. Solo se muestra en vertical.")]
    [SerializeField] private GameObject openButton;

    [Tooltip("Botón 'Cerrar' (X) dentro del panel. Solo se muestra en vertical.")]
    [SerializeField] private GameObject closeButton;

    private int lastState = -1;

    private void Update()
    {
        int state = Screen.height > Screen.width ? 1 : 0;
        if (state == lastState) return;
        lastState = state;

        bool portrait = state == 1;
        if (openButton != null) openButton.SetActive(portrait);
        if (closeButton != null) closeButton.SetActive(portrait);
        if (panel != null) panel.SetActive(!portrait);   // vertical: cerrado; horizontal: abierto
    }

    public void Toggle() { if (panel != null) panel.SetActive(!panel.activeSelf); }
    public void Close()  { if (panel != null) panel.SetActive(false); }
}