using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerManager : SpawnerRuleCtrl
{
    [SerializeField] protected SpecialEnemySpawner specialEnemySpawner;
    public SpecialEnemySpawner SpecialEnemySpawner => specialEnemySpawner;
    [SerializeField] private float ySpacing = 1f;
    private Dictionary<string, Func<string, IEnumerator>> spawnMethods;
    protected override void Awake()
    {
        this.spawnMethods = new Dictionary<string, Func<string, IEnumerator>>
        {
            { "SpecialFit", namePrefab => SpawnRandomPoint2(namePrefab) },
            { "SpecialBat", namePrefab => SpawnRandomPoint(namePrefab) }
        };
        StartCoroutine(this.CoroutineControlSpawn());
    }
    protected override void Start()
    {
        base.Start();
        StartCoroutine(this.AwakeSpawnRandomPoint2("SpecialFit"));

    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpecialEnemySpawner();
    }
    protected virtual void LoadSpecialEnemySpawner()
    {
        if (this.specialEnemySpawner != null) return;
        this.specialEnemySpawner = transform.GetComponent<SpecialEnemySpawner>();
        Debug.Log(transform.name + ": LoadSpecialEnemySpawner", gameObject);
    }
    protected override IEnumerator CoroutineControlSpawn()
    {
        while (true)
        {
            float timer = GameManager.Instance.TimerCtrl.GetTime();

            foreach (var rule in this.spawnRule)
            {
                if (timer >= rule.startTime && timer <= rule.endTime)
                {
                    string namePrefab = this.GetName(rule.maxType, rule.minType);
                    yield return this.SelectSpawnType(namePrefab);
                    break;
                }
            }
            yield return new WaitForSeconds(1f);
        }
    }
    protected virtual IEnumerator SelectSpawnType(string namePrefab)
    {
        if (spawnMethods.TryGetValue(namePrefab, out Func<string, IEnumerator> spawnAction))
            yield return StartCoroutine(spawnAction.Invoke(namePrefab));
        else
            Debug.LogWarning($"Không có hàm spawn cho {namePrefab}");
    }
    protected virtual IEnumerator SpawnRandomPoint(string namePrefab)
    {
        Vector3 pos = SpawnPoint.Instance.RandomPoint();
        Transform prefabObj = SpecialEnemySpawner.Instance.Spawn(namePrefab, pos, Quaternion.identity);
        prefabObj.gameObject.SetActive(true);
        yield return new WaitForSeconds(10f);
    }

    protected virtual IEnumerator SpawnRandomPoint2(string namePrefab)
    {
       
        List<Vector3> listPos = this.GetPosPoint();
        for (int i = 0; i < listPos.Count; i++)
        {
            Transform prefabObj = SpecialEnemySpawner.Instance.Spawn(namePrefab, listPos[i], Quaternion.identity);
            prefabObj.gameObject.SetActive(true);
        }
        yield break;
    }
    protected virtual IEnumerator AwakeSpawnRandomPoint2(string namePrefab)
    {
        List<Transform> prefabsParent = new();
        List<Transform> prefabsChild = new();
        for (int i = 0; i < 2; i++)
        {
            Transform prefabObj = this.specialEnemySpawner.Spawn(namePrefab, Vector3.zero, Quaternion.identity);
            yield return null;
            var newChildren = SpawnerFit("Fit", prefabObj);
            prefabsChild.AddRange(newChildren);
            yield return null;
            prefabsParent.Add(prefabObj);
        }
        yield return null;
        foreach (Transform obj in prefabsChild)
        {
            EnemySpawner.Instance.Despawn(obj);
        }
        foreach (Transform obj in prefabsParent)
        {
            this.specialEnemySpawner.Despawn(obj);
        }
    }
    public virtual List<Transform> SpawnerFit(string namePrefab,Transform obj)
    {
        List<Transform> prefabs = new();
        string name = namePrefab;
        int half = 50 / 2;
        for (int i = -half; i <= half; i++)
        {
            Vector3 spawnPos = transform.position + new Vector3(0f, i * ySpacing, 0f);
            Transform prefabObj = EnemySpawner.Instance.Spawn(name, spawnPos, Quaternion.identity);
            Transform holder = obj.GetComponent<SpecialFit>().SpecialEnemyCtrl.Holder;
            prefabObj.SetParent(holder, false);
            prefabs.Add(prefabObj);
        }
        return prefabs;
    }
    protected virtual List<Vector3> GetPosPoint()
    {
        List<Vector3> listPos = new();
        Vector3 posPlayer = PlayerHolder.Instance.GetObj().position;
        Vector3 pos1 = posPlayer + new Vector3(5f, 0, 0);
        listPos.Add(pos1);
        Vector3 pos2 = posPlayer + new Vector3(-5f, 0, 0);
        listPos.Add(pos2);
        return listPos;
    }
    protected virtual string GetName(int index1, int index2)
    {
        int _nameCurrent = UnityEngine.Random.Range(0, 2) == 0 ? index1 : index2;
        List<Transform> prefabs = SpecialEnemySpawner.Instance.GetListPrefabs();
        string namePrefab = prefabs[_nameCurrent].transform.name;

        return namePrefab;
    }
   
}
