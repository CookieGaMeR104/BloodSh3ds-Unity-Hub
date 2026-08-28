//     AdditionalPrediction
//
//  This Will Add Predictions WithOut Adding Lag To Your Game
//
//     How To SetUp
//
// 1. Create an empty GameObject
// 2. Add this script To The Object 2 Times
// 3. Put The RightHand Controller InTo One
// 4. Put The LeftHand Controller InTo The Other One
using UnityEngine;

public class AdditionalPrediction : MonoBehaviour
{
    [Header("Controller")]
    public Transform target;

    [Header("Prediction_Ammount")]
    public float predictionAmount = 6.75f;

    private Vector3 lastPosition;
    private Vector3 velocity;

    void Start()
    {
        if (target != null)
        {
            lastPosition = target.position;
        }
    }

    void Update()
    {
        if (target == null)
            return;

        // Checks velocity
        velocity = (target.position - lastPosition) / Time.deltaTime;

        // Predicted position
        Vector3 predictedPosition = target.position + velocity * predictionAmount * Time.deltaTime;

        // Moves the Object to predicted position
        transform.position = predictedPosition;

        // Saves last position
        lastPosition = target.position;
    }
}