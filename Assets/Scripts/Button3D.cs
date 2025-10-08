using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button3D : MonoBehaviour
{
    private bool isPressed = false;
    public float pressDuration = 0.5f;
    public Transform buttonTransform;


    void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        { 
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform && !isPressed)
                {
                    StartCoroutine(PressButton());
                }
            }
        }
    }


    private IEnumerator PressButton()
    {
        isPressed = true;
        Vector3 originalPos = buttonTransform.position;
        Vector3 pressedPos = originalPos -  new Vector3(0, 0, 0.4f);


        float elapsedTime = 0f;
        while (elapsedTime < pressDuration) 
        { 
            buttonTransform.position = Vector3.Lerp(originalPos, pressedPos, (elapsedTime / pressDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

                              
        buttonTransform.position = pressedPos;

        yield return new WaitForSeconds(pressDuration);


        elapsedTime = 0f;
        while (elapsedTime < pressDuration)
        {
            buttonTransform.position = Vector3.Lerp(pressedPos, originalPos, (elapsedTime / pressDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }


        buttonTransform.position = originalPos;
        isPressed = false;

    }
}
