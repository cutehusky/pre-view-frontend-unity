using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UniVRM10;
using VRM;

public class ExpressionControl : MonoBehaviour
{
    [SerializeField] private Vrm10Instance vrm10Instance;
    private bool _isSpeaking = false;
    public void Speak()
    {
        _isSpeaking = true;
    }
    
    public void StopSpeak()
    {
        _isSpeaking = false;
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Aa, 0);
    }

    private float _speakTimeout = 0;
    private void RandomSpeak()
    {
        if (!_isSpeaking)
            return;
        if (_speakTimeout <= 0)
        {
            vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Aa, Random.value * 0.5f);
            _speakTimeout = 0.2f;
        }
        _speakTimeout -= Time.deltaTime;
    }
    
    public void Relax()
    {
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Relaxed, 1);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Angry, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Surprised, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Sad, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Happy, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Neutral, 0);
    }
    
    public void Angry()
    {
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Relaxed, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Angry, 1);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Surprised, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Sad, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Happy, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Neutral, 0);
    }
    
    public void Surprised()
    {
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Relaxed, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Angry, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Surprised, 1);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Sad, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Happy, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Neutral, 0);
    }

    public void Sad()
    {
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Relaxed, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Angry, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Surprised, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Sad, 1);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Happy, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Neutral, 0);
    }

    public void Fun()
    {
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Relaxed, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Angry, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Surprised, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Sad, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Happy, 1);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Neutral, 0);
    }
    
    public void Neutral()
    {
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Relaxed, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Angry, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Surprised, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Sad, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Happy, 0);
        vrm10Instance.Runtime.Expression.SetWeight(ExpressionKey.Neutral, 1);
    }
    
    void Update()
    {
        RandomSpeak();
    }
}
