using UnityEngine;

public class player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        //key

        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Debug.Log("GetKeyDown space click");
        //}
        //else if (Input.GetKey(KeyCode.Space))
        //{

        //    Debug.Log("GetKey space click");
        //}
        //else if (Input.GetKeyUp(KeyCode.Space))
        //{
        //    Debug.Log("GetKeyUp space click");
        //}
        //if (Input.anyKeyDown)
        //{
        //    Debug.Log("anykeydown + " +Input.inputString + "키 입력");
        //}

        //mouse

        //if (Input.GetMouseButtonDown(0))
        //{
        //    print("getmousebuttondown 마우스 왼쪽");
        //}
        //else if (Input.GetMouseButton(0))
        //{
        //    print("getmousebutton 마우스 왼쪽");
        //}
        //else if (Input.GetMouseButtonUp(0))
        //{
        //    print("getmousebuttonup 마우스 왼쪽");
        //}
        //if (Input.GetMouseButtonDown(0))
        //{
        //    print("마우스 오른쪽");
        //}

        // scroll


        //Vector2 scroll = Input.mouseScrollDelta;
        //if (scroll.x != 0 || scroll.y != 0)
        //{
        //    print("Scroll Data : " + scroll);
        //}

        //Debug.Log("mouse psosition : " + Input.mousePosition);

        //input manger에 가면 기본적인 18개의 단축키를 볼 수 있다
        //(정확히는 단축어라는 표현에 가깝겠다. 코드이기에 그리고 현재를 기준으로는 30개다.)
        //horizental의 종류는 두가지로 일반적인 하나만 입력 받는 것과
        //조이 스틱 형식으로 두개 다 받는 형식으로 말이다.

        //그리고 getkeyaxis라는 것이 있는 데 앞에 있는 것처럼 하나 하나의 정보를 확인하지 않고
        //한번에 여러 키 정보를 확인할 수 있다. 매개변수는 string

        //float x = Input.GetAxis("Horizontal");

        //float z = Input.GetAxisRaw("Vertical");

        //if (x != 0  || z != 0)
        //{
        //    Debug.Log("x : " + x + ", z : " + z);
        //}

        //getbutton은 getkey와 비슷한데 매개 변수로 사용하는 문자열이 inputmanger에 정의된 단축키라는 점이 다름
        //if (Input.GetButtonDown("Fire1"))
        //{
        //    Debug.Log("Fire Button Down");
        //}
        //if (Input.GetButton("Fire1"))
        //{
        //    Debug.Log("Fire Button");
        //}
        //if (Input.GetButtonUp("Fire1"))
        //{
        //    Debug.Log("Fire Button Up");
        //}
    }
}
