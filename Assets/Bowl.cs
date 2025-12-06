using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Bowl : Food
{
    public GameObject testo;
    private bool isCombined = false;
    private int counteggs = 0;
    public int maxeggs = 3;
    public TutorialManager tutorialManager;
    public float hintDelay = 4f;
    public bool isGrabbed = false;
    public XRGrabInteractable grab;
    void Start()
    {
        tutorialManager = FindObjectOfType<TutorialManager>();
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Egg") && !isCombined)
        {
            counteggs++;
            isCombined = true;
            Destroy(other.gameObject);
            
            StartCoroutine(CombineEggs());
            Debug.Log($"Добавлено яйцо: {counteggs}/{maxeggs}");
            
            // Если достигнуто нужное количество яиц, создаем тесто
            if (counteggs >= maxeggs)
            {
                Debug.Log("Flour and Eggs combined - создано тесто!");
                Instantiate(testo, transform.position, transform.rotation);
                Destroy(gameObject);

                
            }
        }
    }
    IEnumerator CombineEggs()
    {
        yield return new WaitForSeconds(0.2f);
        isCombined = false;
        
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        StartCoroutine(HintTimer());
        isGrabbed = true;
        Debug.Log("Bowl grabbed");

    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;
    }

    IEnumerator HintTimer()
    {
        yield return new WaitForSeconds(hintDelay);
        if (isGrabbed)
        {
            tutorialManager.ShowHint("Возьми миску и поставь её на стол (подсвеченная зона).");
            tutorialManager.hintsUsed++;
        }
    }
}

