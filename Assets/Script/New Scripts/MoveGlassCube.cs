using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveGlassCube : MonoBehaviour
{
    // [Header("Movement Settings")]
    // public Transform endPoint;
    // public float moveSpeed = 2f;
    // public float rotateSpeed = 90f;

    // [Header("Scene Objects")]
    // public GameObject objectToHide;
    // public GameObject glassSlideOutline;
    // public GameObject glassSlideOutlineDummy;
    // public GameObject glassSlideCase;

    // public GameObject glassSlideOnTable;
    // public GameObject glassSlideOnTableOutline;
    // public GameObject miniMicroscope;
    // public GameObject orbitcontrols;
    // public AudioManager audioManager;
    // public AudioClip audioClip;

    // [Header("Dialogue")]
    // public TypewriterEffect typewriter;
    // // public Collider scopeCollider;
    // [TextArea(2, 3)] public string plantCellText = "Now, gently adjust the microscope’s lens to bring the plant cell into clear focus.";
    // [TextArea(2, 3)] public string animalCellText = "Now, gently adjust the microscope’s lens to bring the animal cell into clear focus.";

    // private bool isMoving = false;
    // private bool announced = false;
    // private Quaternion targetRotation;

    // void Start()
    // {
    //     targetRotation = Quaternion.Euler(transform.eulerAngles.x, 0f, transform.eulerAngles.z);
    // }

    // void Update()
    // {
    //     if (Input.GetMouseButtonDown(0))
    //     {
    //         Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    //         if (Physics.Raycast(ray, out RaycastHit hit) && hit.transform == transform)
    //         {
    //             StartMove();
    //             if (objectToHide)
    //             {
    //                 objectToHide.SetActive(false);
    //                 glassSlideOutline.SetActive(true);
    //                 glassSlideOutlineDummy.GetComponent<OutlineBehaviour>().enabled = false;


    //             }

    //         }
    //     }

    //     if (isMoving && endPoint != null)
    //     {
    //         transform.position = Vector3.MoveTowards(transform.position, endPoint.position, moveSpeed * Time.deltaTime);
    //         transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

    //         // When ARRIVED, trigger dialogue ONCE
    //         if (!announced
    //             && Vector3.Distance(transform.position, endPoint.position) <= 0.01f
    //             && Quaternion.Angle(transform.rotation, targetRotation) <= 1f)
    //         {
    //             announced = true;
    //             isMoving = false;
    //             glassSlideOutline.GetComponent<OutlineBehaviour>().enabled = false;
    //             if (glassSlideOnTable.transform.childCount > 0)
    //             {
    //                 Transform child = glassSlideOnTable.transform.GetChild(0);
    //                 MeshRenderer childRenderer = child.GetComponent<MeshRenderer>();
    //                 if (childRenderer != null)
    //                     childRenderer.enabled = true;
    //             }
    //             glassSlideOnTable.GetComponentInChildren<MeshRenderer>().enabled = true;
    //             glassSlideOnTableOutline.SetActive(true);
    //             glassSlideCase.SetActive(false);
    //             orbitcontrols.GetComponent<AdvancedOrbitCamera>().enabled = false;

    //             // scopeOutline.SetActive(true);

    //             miniMicroscope.SetActive(true);

    //             if (typewriter)
    //             {
    //                 string currentScene = SceneManager.GetActiveScene().name.ToLower();
    //                 if (currentScene.Contains("plant"))
    //                 {
    //                     typewriter.StartTypewriter(plantCellText);
    //                     audioManager.PlayAudio(audioClip);
    //                 }
    //                 else if (currentScene.Contains("animal"))
    //                 {
    //                     typewriter.StartTypewriter(animalCellText);
    //                     audioManager.PlayAudio(audioClip);
    //                 }
                      
    //                 else
    //                     typewriter.StartTypewriter("Now, gently adjust the microscope’s lens to bring the sample into focus.");

    //                 // scopeCollider.enabled = true;
    //             }
    //         }
    //     }
    // }

    // public void StartMove()
    // {
    //     isMoving = true;
    //     announced = false;
    // }
}
