using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Granade : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] GameObject granadePrefab;
    private bool isGranadeOnWay = false;
    GameObject granade;
    float granadeVelocity = 500;
    [SerializeField] Text granadeText;
    public float Damage;
    public float Range;
    public float timeToDestroy;
    public int granadeAmount;
    bool canThrow = false;

    void Start()
    {
        updateText();
        granadePrefab.GetComponent<Animator>().enabled = false;
    }
   
    void ThrowGranade()
    {
        isGranadeOnWay = true;
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = (Vector2)((worldMousePos - transform.position));
        direction.Normalize();
        
        granade = Instantiate(granadePrefab, gameObject.transform);
        granade.transform.SetParent(null);
        granade.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        granadeVelocity = (gameObject.transform.localScale.x > 0 && granadeVelocity > 0) || (gameObject.transform.localScale.x < 0 && granadeVelocity < 0) ? granadeVelocity : -granadeVelocity;
        granade.GetComponent<Rigidbody2D>().AddForce(new Vector2(direction.x * granadeVelocity, direction.y * granadeVelocity), ForceMode2D.Force);
         
        if (granade != null)
        { 
            StartCoroutine(ResetAfterDelay());
        }
        

    }

    IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(timeToDestroy);

        if (granade != null)
        {
            granade.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            granade.GetComponent<Animator>().enabled = true;
            granade.transform.localScale = new Vector3(2f, 2f, 2f);
            Destroy(granade, 0.75f);
            SoundManager.PlaySound(SoundManager.Sound.BarrelBoom);
            yield return new WaitForSeconds(0.75f);
            isGranadeOnWay = false;
        }

    }
    public void GranadeCounter()
    {
        if (granadeAmount > 0)
        {
            granadeAmount--;
            canThrow = true;
        }
        else canThrow = false;
    }
    void updateText()
    {
        granadeText.text = granadeAmount.ToString();
    }
    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetMouseButtonDown(1))
        {
            GranadeCounter();
            if (!isGranadeOnWay==true && canThrow == true) ThrowGranade();
            updateText();
        }
    }
}
