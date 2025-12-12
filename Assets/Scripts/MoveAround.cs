using UnityEngine;


public class MoveAround : MonoBehaviour
{
    // -------------------------------------------------------------------------
    // Public Properties:
    // ------------------
    //   Controller
    // -------------------------------------------------------------------------

    #region .  Public Properties  .

    public CharacterController Controller;

    #endregion


    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   Update()
    // -------------------------------------------------------------------------

    #region .  Update()  .
    // -------------------------------------------------------------------------
    //   Method.......:  Update()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Update()
    {
        float x      = Input.GetAxis("Horizontal");
        float z      = Input.GetAxis("Vertical");
        //float rotate = Input.GetAxis("Look Around X");

        Vector3 moveCal = transform.right * x + transform.forward * z;
        Controller.Move(moveCal * 10.0f * Time.deltaTime);

        //GetComponent<Transform>().Rotate(Vector3.up * rotate * 10.0f);

    }   // Update()
    #endregion


}   // class MoveAround
