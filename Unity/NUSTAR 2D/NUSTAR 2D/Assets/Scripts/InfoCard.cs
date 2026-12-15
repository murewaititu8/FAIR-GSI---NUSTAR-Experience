using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfoCard : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI answerText;

    public Image photoImage;
    public TextMeshProUGUI creditText;

    public GameObject detailsPanel;
    public TextMeshProUGUI detailsText;

    // Seconds the pop takes
    public float popDuration = 0.25f;
    // The card starts a bit small then grows to normal size
    public float startScale = 0.85f;

    private Isotope currentIsotope;
    private float popTimer;

    void Start()
    {
        popTimer = popDuration;
        ShowWelcome();
    }

    void Update()
    {
        if (popTimer < popDuration)
        {
            popTimer += Time.deltaTime;

            float t = Mathf.Clamp(popTimer / popDuration, 0f, 1f);

            float eased = 1f - (1f - t) * (1f - t);

            // Lerp slides smoothly between two numbers.
            float scale = Mathf.Lerp(startScale, 1f, eased);
            transform.localScale = new Vector3(scale, scale, 1f);
        }
    }

    public void ShowIsotope(Isotope isotope)
    {
        currentIsotope = isotope;

        nameText.text = isotope.isotopeName;
        questionText.text = "How long do you think it takes for half of these atoms to disappear?";
        answerText.text = "";

        ShowPhoto(isotope);
        detailsPanel.SetActive(false);

        // Starting the pop animation
        popTimer = 0f;
    }

    public void Reveal()
    {
        if (currentIsotope == null) return;

        answerText.text = currentIsotope.Line() + "\n" + currentIsotope.isotopePrint;

        if (currentIsotope.Band() > 0)
        {
            answerText.text += "\nPhysicists call this the half-life.";
        }
    }

    // Hook this to the Nerdy details button's onClick in the Inspector
    public void ToggleDetails()
    {
        if (currentIsotope == null) return;

        detailsPanel.SetActive(!detailsPanel.activeSelf);

        if (detailsPanel.activeSelf)
        {
            detailsText.text = currentIsotope.funFact
                + "\nProtons: " + currentIsotope.isotopeProtons
                + "\nNeutrons: " + currentIsotope.isotopeNeutrons
                + "\nMass number: " + currentIsotope.GetMassNumber()
                + "\nDecays by: " + currentIsotope.mainDecay
                + "\nFound in nature: " + currentIsotope.naturalAbundance;
        }
    }

    // If an isotope has no photo, the image hides itself so nothing breaks
    private void ShowPhoto(Isotope isotope)
    {
        if (isotope.photo != null)
        {
            photoImage.gameObject.SetActive(true);
            photoImage.sprite = isotope.photo;
            creditText.text = isotope.photoCredit;
        }
        else
        {
            photoImage.gameObject.SetActive(false);
            creditText.text = "";
        }
    }

    private void ShowWelcome()
    {
        currentIsotope = null;
        nameText.text = "Tap an isotope";
        questionText.text = "";
        answerText.text = "";

        photoImage.gameObject.SetActive(false);
        creditText.text = "";
        detailsPanel.SetActive(false);
    }
}