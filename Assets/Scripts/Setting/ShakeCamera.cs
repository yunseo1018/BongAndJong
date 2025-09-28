using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShakeCamera : MonoBehaviour
{
    private float shakeTime;
    private float shakeIntensity;

    void Update()
    {
        //if (Input.GetMouseButtonDown(0))
        //{
        //    OnShakeCamera(0.1f, 5f);
        //}
    }

    public void OnShakeCamera(float shakeTime, float shakeIntensity)
    {
        this.shakeTime = shakeTime;
        this.shakeIntensity = shakeIntensity;

        StopCoroutine(ShakeByPosition(shakeIntensity));
        StartCoroutine(ShakeByPosition(shakeIntensity));
    }

    IEnumerator ShakeByPosition(float shakeIntensity )
    {
        // 흔들리기 직전의 시작 위치(흔들림 종료 후 돌아올 위치)
        Vector3 startRotation = transform.eulerAngles;

        float power = shakeIntensity;

        while (shakeTime > 0f)
        {
            float x = Random.Range(-0.5f, 0.5f);
            float y = Random.Range(-0.5f, 0.5f);
            float z = 0;
            // 초기 위치로부터 구 범위(Size 1) * ShakeIntensity의 범위안에서 카메라 위치 변동
            transform.rotation = Quaternion.Euler(startRotation + new Vector3(x, y, z) * power);

            // 시간 감소
            shakeTime -= Time.deltaTime;

            yield return null;
        }

        transform.rotation = Quaternion.Euler(startRotation);
    }
}
