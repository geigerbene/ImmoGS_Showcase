using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

namespace UnityEngine.XR.Interaction.Toolkit
{
    [AddComponentMenu("XR/Input/Action Based ABXY Reader")]
    public class SplatSwitcher : MonoBehaviour
    {
        // XR-Buttons (über Inspector mit XRI-InputActionReferences belegen)
        [Header("Left Hand (Quest: X / Y)")]
        [SerializeField] private InputActionProperty m_LeftPrimary;    // X  = Left/primaryButton
        [SerializeField] private InputActionProperty m_LeftSecondary;  // Y  = Left/secondaryButton

        [Header("Right Hand (Quest: A / B)")]
        [SerializeField] private InputActionProperty m_RightPrimary;   // A  = Right/primaryButton
        [SerializeField] private InputActionProperty m_RightSecondary; // B  = Right/secondaryButton

        // --- Tastatur-Test (Space) ---
        private InputAction _space;   // wird zur Laufzeit angelegt

        // gespeicherte Delegates -> korrektes Abmelden möglich
        private System.Action<InputAction.CallbackContext> _onX, _onY, _onA, _onB;

        void OnEnable()
        {
            // XR Actions aktivieren (XRI-Pattern)
            m_LeftPrimary.EnableDirectAction();
            m_LeftSecondary.EnableDirectAction();
            m_RightPrimary.EnableDirectAction();
            m_RightSecondary.EnableDirectAction();

            // Callbacks definieren & abonnieren
            _onX = _ => Debug.Log("X pressed");
            _onY = _ => Debug.Log("Y pressed");
            _onA = _ => Debug.Log("A pressed");
            _onB = _ => Debug.Log("B pressed");

            if (m_LeftPrimary.action != null) m_LeftPrimary.action.performed += _onX;
            if (m_LeftSecondary.action != null) m_LeftSecondary.action.performed += _onY;
            if (m_RightPrimary.action != null) m_RightPrimary.action.performed += _onA;
            if (m_RightSecondary.action != null) m_RightSecondary.action.performed += _onB;

            // --- Tastatur-Action anlegen & aktivieren ---
            _space = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/space");
            _space.performed += _ => Debug.Log("SPACE pressed");
            _space.Enable();
        }

        void OnDisable()
        {
            // XR-Events sauber abmelden
            if (m_LeftPrimary.action != null) m_LeftPrimary.action.performed -= _onX;
            if (m_LeftSecondary.action != null) m_LeftSecondary.action.performed -= _onY;
            if (m_RightPrimary.action != null) m_RightPrimary.action.performed -= _onA;
            if (m_RightSecondary.action != null) m_RightSecondary.action.performed -= _onB;

            // XR Actions deaktivieren
            m_LeftPrimary.DisableDirectAction();
            m_LeftSecondary.DisableDirectAction();
            m_RightPrimary.DisableDirectAction();
            m_RightSecondary.DisableDirectAction();

            // Tastatur-Action deaktivieren/entsorgen
            if (_space != null) { _space.Disable(); _space.Dispose(); _space = null; }
        }

        // Optionales Polling (falls performed nicht feuert)
        void Update()
        {
            if (Read(m_LeftPrimary) > 0.5f) Debug.Log("X down (poll)");
            if (Read(m_LeftSecondary) > 0.5f) Debug.Log("Y down (poll)");
            if (Read(m_RightPrimary) > 0.5f) Debug.Log("A down (poll)");
            if (Read(m_RightSecondary) > 0.5f) Debug.Log("B down (poll)");

            if (_space != null && _space.ReadValue<float>() > 0.5f)
                Debug.Log("SPACE down (poll)");
        }

        static float Read(InputActionProperty p) => p.action == null ? 0f : p.action.ReadValue<float>();
    }
}
