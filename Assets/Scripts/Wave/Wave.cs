using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//波次配置类
[Serializable]
public class Wave
{
    public enum WaveType { Normal,Boss }

    [Header("波次类型")]
    public WaveType waveType = WaveType.Normal;

    [Header("普通波次设置")]
    public GameObject enemyPrefab;
    public int waveCount;
    public float wavetime;

    [Header("Boss波次设置")]
    public GameObject bossPrefab;
}
