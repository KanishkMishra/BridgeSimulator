using System.Collections;
using UnityEngine;
using TMPro;

public class UsernameInput : MonoBehaviour
{
    public TMP_InputField targetInputField;
    public TMP_Text confirmationText;
    private int maxUsernameLength = 19;

    public void Start() {
        if (targetInputField != null)
        {
            targetInputField.text = PlayerPrefs.GetString("Username", "PLAYER");
        }
    }

    public void AddCharacter(string character)
    {
        if (targetInputField != null && targetInputField.text.Length < maxUsernameLength)
            targetInputField.text += character;
    }

    public void Backspace()
    {
        if (targetInputField != null && targetInputField.text.Length > 0)
            targetInputField.text = targetInputField.text.Substring(0, targetInputField.text.Length - 1);
    }

    public void CloseKeyboard()
    {
        if (targetInputField != null)
        {
            // Ensure name does not exceed the limit
            if (targetInputField.text.Length > maxUsernameLength)
            {
                targetInputField.text = targetInputField.text.Substring(0, maxUsernameLength);
            }

            // save the Username in use
            PlayerPrefs.SetString("Username", targetInputField.text);
            PlayerPrefs.Save(); 
            
            // Show confirmation text
            if (confirmationText != null)
            {
                StartCoroutine(ShowConfirmationText());
            }
        }
    }

    public void OpenKeyboard(TMP_InputField inputField)
    {
        targetInputField = inputField;
    }

    private IEnumerator ShowConfirmationText()
    {
        confirmationText.text = "Username Updated!";   
        yield return new WaitForSeconds(2f); // Show for 2 seconds
        confirmationText.text = "Enter Name:";
    }
}
