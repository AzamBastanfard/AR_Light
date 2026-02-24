using UnityEngine;
using UnityEngine.EventSystems; // برای چک کردن اینکه روی UI تاچ نشده باشد

public class SunController : MonoBehaviour
{
    // این اسکریپت را به گوی خورشید (Sphere) خود متصل کنید.
    // Transform این GameObject همان Transform گوی است که Directional Light فرزند آن است.

    public float rotationSpeed = 0.5f; // سرعت چرخش خورشید
    public float maxTouchDelta = 50f; // حداکثر میزان تغییر لمس برای جلوگیری از پرش‌های ناگهانی

    private Vector2 lastTouchPosition;
    private bool isTouching = false;

    void Update()
    {
        // بررسی ورودی لمسی (برای دستگاه‌های موبایل)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0); // گرفتن اولین لمس

            // اگر لمس روی یک عنصر UI نباشد، آن را پردازش می‌کنیم.
            // این کار برای جلوگیری از تداخل با اسلایدر یا سایر دکمه‌های UI است.
            if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            {
                isTouching = false; // اگر روی UI بود، پردازش نکن
                return;
            }

            if (touch.phase == TouchPhase.Began)
            {
                // وقتی لمس شروع می‌شود، موقعیت فعلی را ذخیره می‌کنیم.
                lastTouchPosition = touch.position;
                isTouching = true;
            }
            else if (touch.phase == TouchPhase.Moved && isTouching)
            {
                // وقتی انگشت جابجا می‌شود
                Vector2 touchDelta = touch.position - lastTouchPosition;

                // محدود کردن دلتا برای جلوگیری از چرخش‌های بیش از حد سریع
                touchDelta.x = Mathf.Clamp(touchDelta.x, -maxTouchDelta, maxTouchDelta);
                touchDelta.y = Mathf.Clamp(touchDelta.y, -maxTouchDelta, maxTouchDelta);

                // چرخش گوی خورشید (که Directional Light فرزند آن است)
                // چرخش حول محور Y برای حرکت افقی خورشید (چپ و راست)
                transform.Rotate(Vector3.up, -touchDelta.x * rotationSpeed * Time.deltaTime, Space.World);
                // چرخش حول محور X برای حرکت عمودی خورشید (بالا و پایین)
                transform.Rotate(Vector3.right, touchDelta.y * rotationSpeed * Time.deltaTime, Space.World);

                lastTouchPosition = touch.position; // به روزرسانی موقعیت لمس قبلی
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                // وقتی لمس پایان می‌یابد
                isTouching = false;
            }
        }
        // اگر برای تست در Editor نیاز به کنترل با ماوس دارید (همانند قبل):
        #if UNITY_EDITOR
        if (Input.GetMouseButton(0) && !EventSystem.current.IsPointerOverGameObject()) // بررسی عدم تداخل با UI
        {
            if (Input.GetMouseButtonDown(0))
            {
                lastTouchPosition = Input.mousePosition;
            }
            Vector2 mouseDelta = (Vector2)Input.mousePosition - lastTouchPosition;

            mouseDelta.x = Mathf.Clamp(mouseDelta.x, -maxTouchDelta, maxTouchDelta);
            mouseDelta.y = Mathf.Clamp(mouseDelta.y, -maxTouchDelta, maxTouchDelta);

            transform.Rotate(Vector3.up, -mouseDelta.x * rotationSpeed * Time.deltaTime, Space.World);
            transform.Rotate(Vector3.right, mouseDelta.y * rotationSpeed * Time.deltaTime, Space.World);
            lastTouchPosition = Input.mousePosition;
        }
        #endif
    }
}