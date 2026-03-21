using UnityEngine;
using UnityEngine.EventSystems;

public class MobileInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Joystick Settings")]
    public RectTransform joystickBG;
    public RectTransform joystickHandle;
    public float handleRange = 80f;
    public float dragThreshold = 20f; // Minimum drag to show joystick

    [Header("Player")]
    public PlayerMovement player;

    [Header("Tap Shoot Effect (Optional)")]
    public GameObject tapShootEffectPrefab;

    [Header("Jump Reset Zone (Rectangle inside joystick)")]
    public RectTransform jumpResetZone; // rectangle inside joystick for jump reset

    private Vector2 fingerStartPos;
    private bool isDragging;
    private bool canJump = true;

    public void OnPointerDown(PointerEventData eventData)
    {
        fingerStartPos = eventData.position;
        isDragging = false;
        canJump = true; // allow jump on new touch
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 delta = eventData.position - fingerStartPos;

        if (!isDragging && delta.magnitude > dragThreshold)
        {
            isDragging = true;
            joystickBG.position = fingerStartPos;
            joystickBG.gameObject.SetActive(true);
            joystickHandle.localPosition = Vector2.zero;
            canJump = true;
        }

        if (isDragging)
        {
            // Move joystick handle
            Vector2 localPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                joystickBG,
                eventData.position,
                eventData.pressEventCamera,
                out localPos
            );

            localPos = Vector2.ClampMagnitude(localPos, handleRange);
            joystickHandle.localPosition = localPos;

            Vector2 input = localPos / handleRange;

            // Horizontal movement
            if (input.x > 0.2f)
                player.MoveRight();
            else if (input.x < -0.2f)
                player.MoveLeft();
            else
                player.StopMoving();

            // Jump
            if (input.y > 0.6f && canJump)
            {
                player.MobileJump();
                canJump = false;
            }

            // Jump reset using rectangle zone
            if (jumpResetZone != null)
            {
                Vector2 handleLocal = joystickHandle.localPosition;
                Vector2 zoneLocal = jumpResetZone.localPosition;

                float halfWidth = jumpResetZone.sizeDelta.x / 2f;
                float halfHeight = jumpResetZone.sizeDelta.y / 2f;

                if (handleLocal.x >= zoneLocal.x - halfWidth &&
                    handleLocal.x <= zoneLocal.x + halfWidth &&
                    handleLocal.y >= zoneLocal.y - halfHeight &&
                    handleLocal.y <= zoneLocal.y + halfHeight)
                {
                    canJump = true; // handle is inside rectangle
                }
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging)
        {
            // Tap-to-fire
            player.MobileShoot();

            if (tapShootEffectPrefab != null)
            {
                Vector3 worldPos;
                RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    joystickBG.parent as RectTransform,
                    eventData.position,
                    eventData.pressEventCamera,
                    out worldPos
                );
                Instantiate(tapShootEffectPrefab, worldPos, Quaternion.identity);
            }
        }

        // Reset joystick visuals
        joystickBG.gameObject.SetActive(false);
        joystickHandle.localPosition = Vector2.zero;
        player.StopMoving();
        isDragging = false;
        canJump = true;
    }
}
