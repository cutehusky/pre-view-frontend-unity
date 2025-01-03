using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainControl : MonoBehaviour
{
    public void Awake()
    {
        WebGLInput.captureAllKeyboardInput = false;
    }
    
    [SerializeField] private List<ExpressionControl> modelList;
    public int currentSelectedModel = 0;
    public void SelectModel(int id)
    {
        modelList[currentSelectedModel].StopSpeak();
        modelList[currentSelectedModel].Neutral();
        modelList[currentSelectedModel].gameObject.SetActive(false);
        currentSelectedModel = id;
        modelList[currentSelectedModel].gameObject.SetActive(true);
        modelList[currentSelectedModel].Neutral();
        modelList[currentSelectedModel].StopSpeak();
    }
    
    public void Speak()
    {
        modelList[currentSelectedModel].Speak();
    }
    
    public void StopSpeak()
    {
        modelList[currentSelectedModel].StopSpeak();
    }
    
    public void Relax()
    {
        modelList[currentSelectedModel].Relax();
    }
    
    public void Angry()
    {
        modelList[currentSelectedModel].Angry();
    }
    
    public void Surprised()
    {
        modelList[currentSelectedModel].Surprised();
    }

    public void Sad()
    {
        modelList[currentSelectedModel].Sad();
    }

    public void Fun()
    {
        modelList[currentSelectedModel].Fun();
    }
    
    public void Neutral()
    {
        modelList[currentSelectedModel].Neutral();
    }
}
