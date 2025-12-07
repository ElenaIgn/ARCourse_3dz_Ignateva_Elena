using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[AddComponentMenu("ARCourse/Sample Script")]


public class SampleScript : MonoBehaviour
{
    public List<SomeData> Data;

    public int IntValue;
    public float FloatValue;
    public double DoubleValue;
    public string StringValue;
    public bool BoolValue;
    [Header("Color for material")]
    [TooltipAttribute("This color will be applied on choosen material")]
    public Color ColorMaterial = Color.cyan;
    [Space(15)]


    public SampleScript SampleComponent;

    [HideInInspector] public float HidenFloat;
    
    [SerializeField] [Range(1.0f, 10.0f)] private float _privateFloatValue;
    [SerializeField] private MessageLogger _logger;

    private Dictionary<string, float> _dict = new Dictionary<string, float>[];
    
    // Start is called before the first frame update
    private void Start()
    {
        foreach (var item in Data)
        {
            _dict.Add(item.Key, item.Data);
        }

    }

    // Update is called once per frame
    private void Update()

    {
        Debug.Log($"IntValue {IntValue}");
        Debug.Log($"FloatValue {FloatValue}");
        Debug.Log($"DoubleValue {DoubleValue}");
        Debug.Log($"StringValue {StringValue}");
        Debug.Log($"BoolValue {BoolValue}");
    }

    [System.Serializable]

    public struct SomeData
    {
        public string Key;
        public float Data;
    }

}

