using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shadows : MonoBehaviour
{
    
    public bool activateEcho;

    public GameObject echo;
    public List<GameObject> pool = new List<GameObject>();

    private float echoCopies;

    [SerializeField] private float frameDuration;

    public Color _color;

    
    // Start is called before the first frame update
    void Awake()
    {
    }

    public GameObject GetShadows() 
    { 
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeInHierarchy)
            {
                pool[i].SetActive(true);
                pool[i].transform.position = transform.position;
                pool[i].transform.rotation = transform.rotation;

                pool[i].GetComponent<SpriteRenderer>().sprite = GetComponent<SpriteRenderer>().sprite;
                pool[i].GetComponent<EchoTrail>()._color = _color;

                return pool[i];
            }
        }

        GameObject obj = Instantiate(echo, transform.position, transform.rotation) as GameObject;

        obj.GetComponent<SpriteRenderer>().sprite = GetComponent<SpriteRenderer>().sprite;
        obj.GetComponent<EchoTrail>()._color = _color;

        pool.Add(obj);
        return obj;

    }

    public void EchoActive()

    {
        echoCopies += frameDuration * Time.deltaTime;

        if (echoCopies > 1) 
        {
            GetShadows();
            echoCopies = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (activateEcho)
        {
            EchoActive();
        }
    }
}
