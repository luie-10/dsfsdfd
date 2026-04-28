using System.Collections;
using UnityEngine;

public class 흔들기 : MonoBehaviour
{
    private static 흔들기 instance;
    public static 흔들기 Instance => instance;
    private float shakeTime;
    private float shakeIntensity;

    // Update is called once per frame
    private void Update()
    {
       if (Input.GetKeyDown("1"))
        {
            OnShakeCamera(0.1f, 1f);
        } 
    }
    /// <summary>
    /// 외부에서 카메라 흔들림을 조작할 때 호출하는 메소드
    /// ex ) OnShakeCamera(1); => 1초간 0.1의 세기로 흔들림
    /// ex ) OnShakeCamera(0.5f,1); => 0.5초간 1의 세기로 흔들림
    /// </summary>
    /// <param name="shakeTime"></param> 흔들림 지속 시간
    /// <param name="shakeIntensity"></param> 흔들림 세기
    public void OnShakeCamera(float shakeTime, float shakeIntensity = 0.1f)
    {
        this.shakeTime = shakeTime;
        this.shakeIntensity = shakeIntensity;

        StopCoroutine("ShakeByPosition");
        StartCoroutine("ShakeByPosition");

    }

    private IEnumerator ShakeByPosition()
    {
        Vector3 startPosition = transform.position;
        
        while(shakeTime > 0.0f)
        {
            //특정 축만 변경하려 한다면 아래의 것
            //float x= Random.Range(-1f,1f);
            //float y = Random.Range(-1f,1f);
            //float z = Random.Range(-1f,1f);
            //transform.position = startPosition + new Vector3(x,y,z) * shakeIntensity;

            //초기 위치로 부터 구 범위(size 1) * shakeIntensity의 범위 안에서 카메라 위치 변동
            transform.position = startPosition + Random.insideUnitSphere  * shakeIntensity;

            shakeTime-=Time.deltaTime;
            yield return null;

        }
        transform.position = startPosition;
    }
}
