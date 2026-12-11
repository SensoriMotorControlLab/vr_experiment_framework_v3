using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.Text;
using UXF;
using TMPro;
using UnityEditor;
using System.Diagnostics.Eventing.Reader;

public class ProjectileTask : BaseTask
{
    /// <summary>
    /// Position of the hand during flick
    /// </summary>
    List<Vector4> handPos = new List<Vector4>();
    /// <summary>
    /// Visible ball travel position
    /// </summary>
    List<Vector3> ballPos = new List<Vector3>();
    List<Vector3> ballPosInTarget = new List<Vector3>();
    List<float> ballTime = new List<float>();
    List<float> ballDistToTarget = new List<float>();
    List<float> stepTime = new List<float>();

    List<float> targetPosX = new List<float>();
    List<float> targetPosZ = new List<float>();
    /// <summary>
    /// True ball/tool object
    /// </summary>
    [SerializeField]
    GameObject ball;
    [SerializeField]
    GameObject water;
    [SerializeField]
    GameObject otherWater;
    /// <summary>
    /// Collider to check if the pariticpant hit into the wrong area
    /// </summary>
    [SerializeField]
    List<Target> outOfBoundsCollider;
    /// <summary>
    /// Feedback text
    /// </summary>
    [SerializeField]
    Text displayText;
    [SerializeField]
    TextMeshProUGUI breakText;
    [SerializeField]
    TextMeshProUGUI ballDisplayText;
    [SerializeField]
    Canvas ballCanvas;
    [SerializeField]
    AudioSource ballAudio;
    [SerializeField]
    AudioSource prefabAudio;
    [SerializeField]
    AudioClip correctAudioClip;
    [SerializeField]
    AudioClip incorrectAudioClip;
    [SerializeField]
    AudioSource waterAudio;
    [SerializeField] private AnimatedWaterTexture waterSurfaceAnimation;
    private float alertDuration = 2.0f;
    private float alertTimer = 0f;
    /// <summary>
    /// Visible ball travel line
    /// </summary>
    LineRenderer visBallTravelPath;
    List<Vector3> globalBallPos = new List<Vector3>();
    /// <summary>
    /// Color of the line renderer
    /// </summary>
    Color lineColor = Color.white;
    /// <summary>
    /// Hand start pos
    /// </summary>
    Vector3 startPos;
    /// <summary>
    /// Hand end pos
    /// </summary>
    Vector3 endPos;
    /// <summary>
    /// The position the ball was closest to the center of the target
    /// </summary>
    Vector3 closestToCenter;
    /// <summary>
    /// The normalized vector the ball will launch
    /// </summary>
    Vector3 launchVec;
    /// <summary>
    /// The vector the ball will launch
    /// </summary>
    Vector3 launchVel;
    /// <summary>
    /// Which button to look for to check for button held
    /// </summary>
    string buttonCheck = "";
    /// <summary>
    /// Speed to determine the ball came to a stop
    /// </summary>
    const float END_SPEED = 0.1f;
    /// <summary>
    /// Force to launch the ball
    /// </summary>
    const float LAUNCH_FORCE = 1.0f;
    /// <summary>
    /// Distance for ball to be from target before incrementing step
    /// </summary>
    const float PAST_TARGET_DIST = 0.05f;
    /// <summary>
    /// Minimum magnitude to be considered a launch
    /// </summary>
    const float MIN_MAG = 1.0f;
    /// <summary>
    /// Distance to determine the participant is flicking the ball
    /// </summary>
    const float FLICK_DIST = 0.3f;
    const float CURSOR_CONTACT_TOLERANCE = 0.025f;
    const int CONTACT_VELOCITY_SAMPLE_COUNT = 5;
    /// <summary>
    /// Time in seconds to display a prompt
    /// </summary>
    const float DISPLAY_TIME = 1.5f;
    /// <summary>
    /// Width of the line rendered visible ball path complete
    /// </summary>
    const float LINE_SIZE = 0.025f;
    const float BALL_MAX_ANGULAR_VEL = 240.0f;
    bool hitTarget = false;

    string currentType = "";

    float waterSpeedJson = 0.0f;
    float waterInertia = 0.0f;
    float breakTime = 0.0f;
    static int totalScore = 0;
    public TextMeshProUGUI scoreText;

    public TextMeshProUGUI trialsRemainingText;

    float closestDistance = float.MaxValue;
    Vector2 closestBallPosToTarget;
    float debrisSpawnRate;
    int debrisCount;
    DebrisSpawner debrisSpawner;
    Vector3 cursorPos;
    Vector3 throwVel;
    Vector2 absTurning;
    string finalBallState;
    float targetScale;
    float waterSpeed;
    GameObject poleOne;
    GameObject poleTwo;
    float targetWidth;

    private List<Vector3> handPositions = new List<Vector3>();
    private int pointsToConsider = 10;
    private float timeToWait = 0.0f;
    private Coroutine coroutine;
    private bool isFisrtInvisible = true;
    private GameObject invisibleTrailCard;
    // private bool hasLaunched = false;
    Target targetScript;
    // public BallMovement ballMovement;
    public BallMovement2026 ballMovement2026;
    public GameObject throwWarning;
    public GameObject WaterCurrentAlert;
    private bool showAlert;

    int slowCounter = 0;
    List<Vector2> launchVelocityTracker = new List<Vector2>();
    List<float> launchSpeedTracker = new List<float>();
    List<float> launchAngleTracker = new List<float>();
    List<Vector3> contactVelocitySamples = new List<Vector3>();
    List<Vector3> contactPositionSamples = new List<Vector3>();
    float targetDistance = 0.0f;

    //Used to fix some weird issue with incrementing trial numbers
    int numInBlock = 0;

    bool isMainBallComplete = false;
    bool checkBallEnd = true;
    bool isBreakDone = false;
    bool cursorIntersectionLogged = false;
    bool cursorLocked = false;
    static bool cursorHasBeenPlaced = false;
    static Vector3 placedCursorPosition;
    static Quaternion placedCursorRotation;

    Vector3 redCursorPosition;
    Vector3 ControllerToTarget = Vector3.zero;
    float controllerToTargetDistance = 0f;
    float ballToTargetDistance = 0f;


    // Start is called before the first frame update
    void Start()
    {
        targetScript = target.transform.GetChild(0).GetComponent<Target>();
    }

    // Vector3 CalculateThrowDirectionSimplified()
    // {
    //     if (handPositions.Count < 2)
    //         return Vector3.zero;

    //     Vector3 directionSum = Vector3.zero;
    //     int validPoints = Mathf.Min(pointsToConsider, handPositions.Count - 1);

    //     // Average deltas of the last few points
    //     for (int i = handPositions.Count - validPoints; i < handPositions.Count - 1; i++)
    //     {
    //         directionSum += handPositions[i + 1] - handPositions[i];
    //     }

    //     Vector3 direction = directionSum / validPoints;
    //     return direction.normalized;
    // }


    void ShowThrowWarning()
    {
        throwWarning.SetActive(true);
        prefabAudio.clip = incorrectAudioClip;
        // prefabAudio.Play();
        StartCoroutine(HideThrowWarning());
    }

    bool IsControllerIntersectingCursor(out Vector3 handPosition)
    {
        handPosition = Vector3.zero;

        if (!ExperimentController.Instance.UseVR || !cursor || !cursorLocked)
            return false;

        Collider cursorCollider = cursor.GetComponent<Collider>();
        if (!cursorCollider)
            return false;

        handPosition = foundSphere
            ? foundSphere.transform.position
            : InputHandler.Instance.GetHandPosition();
            
        Vector3 closestPoint = cursorCollider.ClosestPoint(handPosition);
        bool intersects = Vector3.Distance(handPosition, closestPoint) <= CURSOR_CONTACT_TOLERANCE;

        if (intersects && !cursorIntersectionLogged)
        {
            Debug.Log("VR controller intersects placed cursor at " + handPosition);
            cursorIntersectionLogged = true;
        }

        return intersects;
    }

    Vector3 GetAverageContactVelocity()
    {
        if (contactVelocitySamples.Count == 0)
            return Vector3.zero;

        Vector3 velocitySum = Vector3.zero;

        foreach (Vector3 velocity in contactVelocitySamples)
            velocitySum += velocity;

        return velocitySum / contactVelocitySamples.Count;
    }

    Vector3 CalculateContactThrowDirection()
    {
        if (contactPositionSamples.Count < 2)
            return Vector3.zero;

        Vector3 directionSum = Vector3.zero;

        for (int i = 1; i < contactPositionSamples.Count; i++)
            directionSum += contactPositionSamples[i] - contactPositionSamples[i - 1];

        directionSum.y = 0.0f;
        directionSum.z = Mathf.Abs(directionSum.z);
        return directionSum.normalized;
    }

    IEnumerator HideThrowWarning()
    {
        yield return new WaitForSeconds(1.0f);
        throwWarning.SetActive(false);
    }

    void FixedUpdate()
    {
        // if (!hasLaunched)
        switch (currentStep)
        {
             case 1:
                {
                    if (Input.GetKeyDown(KeyCode.R))
                    {
                        CursorController.Instance.TrackingEnabled = true;
                        cursorLocked = false;
                        cursorHasBeenPlaced = false;
                        cursorIntersectionLogged = false;
                        contactVelocitySamples.Clear();
                        contactPositionSamples.Clear();
                        Debug.Log("Cursor replacement enabled");
                    }

                    if (Input.GetButtonDown(buttonCheck) && !cursorLocked)
                    {
                        if (ExperimentController.Instance.UseVR)
                        {
                            GameObject sphere = GameObject.Find("Sphere");
                            Vector3 placedPosition = sphere
                                ? sphere.transform.position
                                : InputHandler.Instance.GetHandPosition();
                            // placedPosition.x += 0.025f;
                            // placedPosition.y -= 0.025f;
                            cursor.transform.position = placedPosition;
                            cursor.transform.rotation = InputHandler.Instance.GetHandRotation();
                            redCursorPosition = cursor.transform.position;
                            CursorController.Instance.TrackingEnabled = false;
                            cursorLocked = true;
                            cursorHasBeenPlaced = true;
                            placedCursorPosition = placedPosition;
                            placedCursorRotation = cursor.transform.rotation;
                        }
                    }

                    // //If the button is pressed
                    // if(Input.GetButtonDown(buttonCheck) && !cursorLocked)
                    // {
                    //     startPos = ExperimentController.Instance.UseVR ? InputHandler.Instance.GetHandPosition() : GetMousePos();
                    //     cursorPos = startPos;
                    //     launchVelocityTracker.Clear();
                    //     launchSpeedTracker.Clear();
                    //     launchAngleTracker.Clear();
                    //     handPos.Clear();
                    //     handPositions.Clear();
                    //     handPositions.Add(cursorPos);
                    //     handPos.Add(new Vector4(cursorPos.x, cursorPos.y, cursorPos.z, Time.time));
                    //     launchVec = CalculateThrowDirectionSimplified();
                    //     launchVec.y = 0.0f;
                    //     launchVelocityTracker.Add(new Vector2(launchVec.x, launchVec.z));
                    //     launchSpeedTracker.Add(ExperimentController.Instance.UseVR ? InputHandler.Instance.GetHandVelocity("RightHand").magnitude * LAUNCH_FORCE: LAUNCH_FORCE);
                    //     launchAngleTracker.Add(Vector3.Angle(Vector3.right, launchVec));

                    //     if (ExperimentController.Instance.UseVR)
                    //     {
                    //         CursorController.Instance.TrackingEnabled = false;
                    //         cursorLocked = true;
                    //         cursorHasBeenPlaced = true;
                    //         placedCursorPosition = CursorController.Instance.CursorPos;
                    //         placedCursorRotation = CursorController.Instance.CursorRot;
                    //     }

                    }

                    if (!cursorLocked)
                        return;

                    if (ExperimentController.Instance.UseVR)
                    {
                        contactPositionSamples.Add(InputHandler.Instance.GetHandPosition());
                       
                        if (contactPositionSamples.Count > CONTACT_VELOCITY_SAMPLE_COUNT)
                            contactPositionSamples.RemoveAt(0);

                        Vector3 currentVelocity = InputHandler.Instance.GetHandVelocity(InputHandler.Instance.GetDominantHandString());
                        currentVelocity.y = 0.0f;
                        contactVelocitySamples.Add(currentVelocity);

                        if (contactVelocitySamples.Count > CONTACT_VELOCITY_SAMPLE_COUNT)
                            contactVelocitySamples.RemoveAt(0);

                        // float ball_z = ball.transform.position.z;
                        // float controller_z = currentVelocity.z;

                        // Vector3 ControllerToTarget = target.transform.position - currentVelocity;
                        // Vector3 BallToTarget = target.transform.position - ball.transform.position;

                        // // distance from controller to target vs distance from home to target
                        // float controllerToTargetDistance = ControllerToTarget.magnitude;
                        // float ballToTargetDistance = BallToTarget.magnitude;
                    }

                    // else if (Input.GetButton(buttonCheck))
                    // {
                    //     cursorPos = GetMousePos();
                    //     handPositions.Add(cursorPos);
                    //     handPos.Add(new Vector4(cursorPos.x, cursorPos.y, cursorPos.z, Time.time));
                    //     launchVec = CalculateThrowDirectionSimplified();
                    //     launchVec.y = 0.0f;
                    //     launchVelocityTracker.Add(new Vector2(launchVec.x, launchVec.z));
                    //     launchSpeedTracker.Add(ExperimentController.Instance.UseVR ? InputHandler.Instance.GetHandVelocity("RightHand").magnitude * LAUNCH_FORCE: LAUNCH_FORCE);
                    //     launchAngleTracker.Add(Vector3.Angle(Vector3.right, launchVec));
                    // }
                    // else if (Input.GetButtonUp(buttonCheck))
                    // {
                    //     startPos = Vector3.zero;
                    //     cursorPos = Vector3.zero;
                    // }
                    //Debug.Log("Distance from start: " +Vector3.Distance(cursorPos, startPos));

                    
                    if (ExperimentController.Instance.UseVR)
                    {

                        // if (hasLaunched)
                        //     return;

                        if (IsControllerIntersectingCursor(out Vector3 handPosition))
                        {
                            Vector3 controllerVelocity = GetAverageContactVelocity();
                            ControllerToTarget = target.transform.position - handPosition;

                            float controllerToTargetDistance = ControllerToTarget.magnitude;
                            float ballToTargetDistance = (target.transform.position - ball.transform.position).magnitude;
                            float ballRadius = ball.GetComponent<SphereCollider>().radius * ball.transform.lossyScale.x;

                            Debug.Log("ControllerToTarget: " + ControllerToTarget + ", ballToTarget: " + ballToTargetDistance);

                            // if controller movement is away from the target OR the controller is closer to the target than the ball (minus the ball radius), disable ball collider and ignore the throw
                            if (Vector3.Dot(controllerVelocity, ControllerToTarget.normalized) < 0.0f || (controllerToTargetDistance < ballToTargetDistance - ballRadius))
                            {
                                ball.GetComponent<Collider>().enabled = false;
                                Debug.Log("Controller contact velocity is going away from the target direction. Ignoring throw.");
                                return;
                            }

                            else
                            {
                                ball.GetComponent<Collider>().enabled = true;
                            }

                            // // if the controller has exceeded the home position, disable ball collider
                            // if (controller_z > home_z)
                            // {
                            //     ball.GetComponent<Collider>().enabled = false;
                            //     Debug.Log("Controller has exceeded the home position. Ignoring throw.");
                            //     return;
                            // }


                            // Debug.Log("Controller contact velocity: " + controllerVelocity + ", speed: " + controllerVelocity.magnitude);
                            launchVec = CalculateContactThrowDirection();
                            throwVel = launchVec * (controllerVelocity.magnitude * LAUNCH_FORCE);

                            Debug.Log("Calculated throw velocity: " + throwVel + ", magnitude: " + throwVel.magnitude);


                            // grab difference between recent and last sample of launch velocity
                            float diff = 0f;
                            if (contactPositionSamples.Count >= 2)
                            {
                                Vector3 recent = contactPositionSamples[contactPositionSamples.Count - 1];
                                Vector3 last = contactPositionSamples[contactPositionSamples.Count - 2];
                                diff = Vector3.Distance(recent, last);
                                // Debug.Log("Difference between recent and last sample: " + diff);
                            }


                            // weak throw WITH ATTEMPT
                            if (throwVel.magnitude < MIN_MAG || launchVec == Vector3.zero)
                            {
                                if (diff > 0.0075f)
                                {
                                    
                                    ShowThrowWarning();
                                    Debug.LogWarning("VR launch blocked: speed=" + throwVel.magnitude + ", direction=" + launchVec + ", samples=" + contactPositionSamples.Count);
                                }
                                else
                                {
                                    throwWarning.SetActive(false);
                                }
                                return;
                            }

                            // hasLaunched = true;
                            ballMovement2026.velocity = throwVel;
                            cursor.SetActive(false);
                            InputHandler.Instance.SendHapticFeedback(InputHandler.Instance.GetDominantHandString(), 1.0f, 0.2f);
                            throwWarning.SetActive(false);
                            IncrementStep();
                            stepTime.Add(Time.time);
                        
                        }
                    }
                    /*
                    else if (Vector3.Distance(cursorPos, startPos) > FLICK_DIST && launchVec.z > 0)
                    {
                        throwVel = launchVec * LAUNCH_FORCE;

                        launchVel = throwVel;

                        if (throwVel.magnitude < MIN_MAG)
                        {
                            return;
                        }

                        // ballMovement.velocity = launchVel;
                        ballMovement2026.velocity = launchVel;
                        cursor.SetActive(false);

                        if(ExperimentController.Instance.UseVR)
                            InputHandler.Instance.SendHapticFeedback("RightHand", 0.9f, 1.0f);

                        IncrementStep();
                        

                        stepTime.Add(Time.time);
                    }
                    */
                //     if(Input.GetButtonUp(buttonCheck) && throwVel.magnitude < MIN_MAG)
                //     {
                //         Debug.Log("The throw was too weak, try again");
                //         handPos.Clear();
                //         handPositions.Clear();
                //         launchVec = Vector3.zero;
                //         slowCounter++;
                //         ShowThrowWarning();
                //     }
                // }
                break;
        }
    }

    IEnumerator DelayStart()
    {
        yield return new WaitForSeconds(timeToWait); 

        if(invisibleTrailCard.activeInHierarchy)
        {
            invisibleTrailCard.SetActive(false);
        }

        //If we are using VR use the VR hand position else get the
        //converted mouse position
        startPos = GetMousePos();
        cursorPos = startPos;

        IncrementStep();

        //increment step time
        stepTime.Add(Time.time);
    }

    IEnumerator DelayStartShowTarget()
    {
        yield return new WaitForSeconds(timeToWait);

        //If we are using VR use the VR hand position else get the
        //converted mouse position
        startPos = GetMousePos();
        cursorPos = startPos;

        IncrementStep();

        target.SetActive(true);
        //increment step time
        stepTime.Add(Time.time);
    }

    IEnumerator DelayedIncrementStep(float timeInSeconds)
    {
        yield return new WaitForSeconds(timeInSeconds);
        
        IncrementStep();
    }

    // Update is called once per frame
    void Update()
    {

        if (WaterCurrentAlert.activeSelf != showAlert)
        {
            WaterCurrentAlert.SetActive(showAlert);
        }

        if (showAlert)
        {
            alertTimer += Time.deltaTime;
            if (alertTimer >= alertDuration)
            {
                alertTimer = 0f;
                showAlert = false;
                WaterCurrentAlert.SetActive(false);
            }
            else
            {
                // WaterCurrentAlert.SetActive(false);
                return;
            }
        }

        switch (currentStep)
        {
            //Participant returns to home
            case 0:
                if(coroutine == null)
                {
                    if (taskType != "invisible")
                    {
                        //target.SetActive(true);
                        coroutine = StartCoroutine(DelayStartShowTarget());
                    }
                    else
                    {
                        coroutine = StartCoroutine(DelayStart());
                    }
                }

                break;
            #region Launch ball
            //Track cursor(hand position) and launch when certain distance from home
            case 1:
                {
                    
                }
                break;
            #endregion
            //Ball is launched, tracking for colliding with target, missing target, or slowing down
            case 2:
                {
                    // ballMovement.canSimulate = true;
                    ballMovement2026.canSimulate = true;
                    string displayMsg = "";
                    int points = 0;

                    if (waterSpeedJson >= 0 && absTurning.x < ball.transform.position.x)
                    {
                        absTurning = new Vector2 (ball.transform.position.x, ball.transform.position.z);
                    }
                    else if(waterSpeedJson < 0 && absTurning.x > ball.transform.position.x)
                    {
                        absTurning = new Vector2 (ball.transform.position.x, ball.transform.position.z);
                    }

                    //DebugDrawLaunchVec();
                    ClosestPointToTarget(ball.transform.position);
                    /*
                    Vector3 toTarget = target.transform.position - home.transform.position;
                    Vector3 toBall = target.transform.position - ball.transform.position;
                    float dot = Vector3.Dot(toTarget, toBall);
                    */
                    Vector3 skewedPos = new Vector3(ball.transform.position.x, home.transform.position.y - ball.GetComponent<SphereCollider>().bounds.size.y * 3/4, ball.transform.position.z);
                    globalBallPos.Add(ball.transform.position);

                    //Ball hit the target
                    if (targetScript.TargetHit && isMainBallComplete == false)
                    {
                        isMainBallComplete = true;
                        // ballRB.isKinematic = true;

                        finalBallState = "Hit";

                        lineColor = Color.green;
                        hitTarget = true;
                        
                        points = CalculatePoints();
                        totalScore += points;

                        displayMsg = "Target hit\n" + points + " points";

                        prefabAudio.clip = correctAudioClip;

                        closestDistance = 0.0f;
                    }
                    //Ball slowed down
                    else if (ballMovement2026.velocity.magnitude <= END_SPEED && isMainBallComplete == false)
                       {
                        isMainBallComplete = true;
                        // ballRB.isKinematic = true;

                        if(ball.transform.position.x > target.transform.position.x)
                        {
                            finalBallState = "To the right";
                        }
                        else
                        {
                            finalBallState = "To the left";
                        }

                        lineColor = Color.yellow;
                        hitTarget = false;

                        points = CalculatePoints();
                        totalScore += points;

                        displayMsg = "Ball came to a stop\n" + points + " points";

                        prefabAudio.clip = incorrectAudioClip;
                    }
                    else if((targetDistance < Vector3.Distance(Vector3.zero, ball.transform.position) || ball.transform.position.z > target.transform.position.z) && waterSpeed == 0 && !isMainBallComplete)
                    {
                        isMainBallComplete = true;
                        // ballRB.isKinematic = true;

                        if(ball.transform.position.x > target.transform.position.x)
                        {
                            finalBallState = "To the right";
                        }
                        else
                        {
                            finalBallState = "To the left";
                        }

                        lineColor = Color.yellow;
                        hitTarget = false;

                        points = CalculatePoints();
                        totalScore += points;

                        displayMsg = "Ball came to a stop\n" + points + " points";

                        prefabAudio.clip = incorrectAudioClip;
                    }
                    //Ball went out of bounds
                    else if(!isMainBallComplete)
                    {
                        foreach (Target t in outOfBoundsCollider)
                        {
                            if (t.TargetHit)
                            {
                                isMainBallComplete = true;
                                // ballRB.isKinematic = true;

                                finalBallState = "Missed";

                                lineColor = Color.red;
                                hitTarget = false;

                                points = 0;
                                displayMsg = "Ball out of bounds\n0 points";

                                prefabAudio.clip = incorrectAudioClip;

                                break;
                            }
                        }
                    }

                    if(!isMainBallComplete)
                    {
                        ballPos.Add(skewedPos);
                        ballDistToTarget.Add(Vector3.Distance(ball.transform.position, target.transform.position));
                        ballTime.Add(Time.time);
                    }

                    //Check if launch vector is going against the water
                    if (waterSpeed != 0.0f && !isMainBallComplete)
                    {
                        Bounds ballBounds = ball.GetComponent<Collider>().bounds;
                        float checkX;

                        //Moving to the left
                        if (waterSpeed < 0)
                        {
                            checkX = home.transform.position.x < target.transform.position.x ? home.transform.position.x : target.transform.position.x;
                            checkX -= ballBounds.size.x * 3;
                            if (ball.transform.position.x < checkX)
                            {
                                isMainBallComplete = true;
                                hitTarget = false;
                                lineColor = Color.red;

                                //Stop the ball
                                ballMovement2026.velocity = Vector3.zero;
                                ballMovement2026.canSimulate = false;
                            


                                ballAudio.Stop();

                                points = CalculatePoints();

                                finalBallState = "Missed";
                                displayMsg = "Missed the target\n" + points + " points";

                                totalScore += points;
                                prefabAudio.clip = incorrectAudioClip;
                            }
                        }
                        //Moving to the right
                        else if (waterSpeed > 0)
                        {
                            checkX = home.transform.position.x > target.transform.position.x ? home.transform.position.x : target.transform.position.x;
                            checkX += ballBounds.size.x * 3;

                            if (ball.transform.position.x > checkX)
                            {
                                isMainBallComplete = true;
                                hitTarget = false;
                                lineColor = Color.red;

                                //Stop the ball
                                ballMovement2026.velocity = Vector3.zero;
                                ballMovement2026.canSimulate = false;

                                ballAudio.Stop();

                                points = CalculatePoints();

                                finalBallState = "Missed";
                                displayMsg = "Missed the target\n" + points + " points";

                                totalScore += points;
                                prefabAudio.clip = incorrectAudioClip;
                            }
                        }
                    }

                    if (isMainBallComplete)
                    {
                        ShowFeedback(points, displayMsg);
                        UpdateScoreboardUI();
                        IncrementStep();
                        //This is in case of a weird edge case where the ball stops inside the target
                        //StartCoroutine(DelayedIncrementStep(2.0f));
                        stepTime.Add(Time.time);
                    }
                }
                break;
            //Let the ball move until a certain condition
            case 3:
                {
                    //While the ball is in the collider
                    if (targetScript.IsColliding && checkBallEnd)
                    {
                        // ballMovement.canSimulate = true;
                        ballMovement2026.canSimulate = true;

                        checkBallEnd = false;

                        Vector3 skewedPos = new Vector3(ball.transform.position.x, home.transform.position.y - ball.GetComponent<SphereCollider>().bounds.size.y * 3 / 4, ball.transform.position.z);

                        ballPosInTarget.Add(skewedPos);
                    }
                    //Ball has exited the target or has not hit the target
                    else if (!targetScript.IsColliding && Vector3.Distance(ball.transform.position, target.transform.position) > PAST_TARGET_DIST || ballMovement2026.velocity == Vector3.zero && checkBallEnd)
                    {
                        //Stop the ball
                        ballMovement2026.velocity = Vector3.zero;
                        // ballMovement.canSimulate = false;
                        ballMovement2026.canSimulate = false;

                        ballAudio.Stop();

                        checkBallEnd = false;

                        if (ballPosInTarget.Count == 0)
                        {
                            ballPosInTarget.Add(new Vector3(ball.transform.position.x, home.transform.position.y - ball.GetComponent<SphereCollider>().bounds.size.y * 3 / 4, ball.transform.position.z));
                        }

                        closestToCenter = ballPosInTarget[0];

                        for(int i = 1; i < ballPosInTarget.Count; i++)
                        {
                            Vector3 v = ballPosInTarget[i];
                            float smallestDist = Vector3.Distance(target.transform.position, closestToCenter);
                            float dist = Vector3.Distance(target.transform.position, v);

                            if(dist < smallestDist)
                            {
                                closestToCenter = v;
                            }
                        }
                        
                        Debug.Log("CurrentTrialNum " + (ExperimentController.Instance.Session.CurrentTrial.numberInBlock - 1));
                        Debug.Log("TotalTrialNum " + (totalTrials - 1));
                        Debug.Log("breakTime > 0.0f " + (breakTime > 0.0f));
                        Debug.Log("Current==Total " + ((ExperimentController.Instance.Session.CurrentTrial.numberInBlock - 1) == (totalTrials - 1)));


                        if (breakTime > 0.0f && (ExperimentController.Instance.Session.CurrentTrial.numberInBlock - 1) == (totalTrials - 1))
                        {
                            Debug.Log("Applying break time");
                            StartCoroutine(DisplayBreak());   
                        }
                        else
                        {
                            StartCoroutine(DelayedIncrementStep(1.0f));
                        }
                        //IncrementStep();
                    }
                }
                break;
            //Displaying feedback
            case 4:
                {

                }
                break;
        }
    }

    private void ShowFeedback(int points, string feedbackMsg)
    {
        if (taskType != "invisible")
        {
            StartCoroutine(DisplayMessage(feedbackMsg));
            int index = ballPos.Count - 1 > 0 ? ballPos.Count - 1 : 0;
            ballCanvas.transform.position = ballPos[index];
            ballDisplayText.text = "+" + points;

            prefabAudio.Play();
        }
        else
        {
            ballCanvas.transform.position = new Vector3(0.0f, -100.0f, 0.0f);
            ballDisplayText.text = "";
            //IncrementStep();
        }
    }


    IEnumerator DisplayMessage(string displayMessage = "")
    {
        //float delayTime = 0.0f;

        visBallTravelPath.positionCount = globalBallPos.Count;
        visBallTravelPath.SetPositions(globalBallPos.ToArray());
        visBallTravelPath.startColor = visBallTravelPath.endColor = lineColor;

        //Display feedback text here
        if (displayMessage.Length > 0)
        {
            displayText.text = displayMessage;
        }
        /*
        while (delayTime <= DISPLAY_TIME)
        {
            delayTime += Time.fixedDeltaTime;
            yield return null;
        }

        IncrementStep();
        */
        yield return new WaitForSeconds(DISPLAY_TIME);
    }

    IEnumerator WakeController(float intervalSeconds)
    {
        WaitForSeconds wait = new WaitForSeconds(intervalSeconds);

        while (true)
        {
            InputHandler.Instance.SendHapticFeedback(InputHandler.Instance.GetDominantHandString(), 0.25f, 0.1f);
            yield return wait;
        }

    }

    IEnumerator DisplayBreak()
    {
        float currentBreakTime = breakTime;

        // Coroutine wakeRoutine = StartCoroutine(WakeController(2.0f));

        while(currentBreakTime > 0.0f)
        {
            breakText.text = "TAKE A BREAK!\n" + ((int)currentBreakTime);
            currentBreakTime -= Time.deltaTime;
            yield return null;
        }

        // if (wakeRoutine != null)
        // {
        //     StopCoroutine(wakeRoutine);
        // }
        IncrementStep();
        yield return new WaitForEndOfFrame();
    }

    private void UpdateScoreboardUI()
    {
        trialsRemainingText.text = "Trials Remaining: " + ExperimentController.Instance.GetTotalTrials();

        if (scoreText != null)
        {
            scoreText.text = "Score: " + totalScore.ToString();
        }
    }

    private void DebugDrawLaunchVec()
    {
        float dist = Vector3.Distance(startPos, endPos);
        Vector3 dir = endPos - startPos;
        Debug.DrawRay(home.transform.position, dir.normalized * dist, Color.red);
    }

    private int CalculatePoints()
    {
        int points = 0;

        if (hitTarget)
        {
            points = 5;
        }
        else
        {
            float distanceFromTarget = Vector3.Distance(target.transform.position, ballPos[ballPos.Count - 1]);

            foreach(Vector3 v in ballPos)
            {
                float d = Vector3.Distance(v, target.transform.position);
                if(d < distanceFromTarget)
                {
                    //Debug.Log("New distance " + d);
                    distanceFromTarget = d;
                }
            }

            float targetWidth = target.GetComponent<MeshRenderer>().bounds.size.x;

            //Debug.Log("Target distance " + distanceFromTarget);
            //Debug.Log("Target width " + targetWidth);

            if (distanceFromTarget > 2 * targetWidth)
                points = 0;
            else if (distanceFromTarget <= 2 * targetWidth)
                points = 3;
        }

        if (points == 5)
            lineColor = Color.green;
        else if (points == 3)
            lineColor = Color.yellow;
        else
            lineColor = Color.red;

        Debug.Log("Scored " + points + " points");
        return points;
    }

    private void ClosestPointToTarget(Vector3 location)
    {
        Collider targetCollider = target.transform.GetChild(0).GetComponent<Collider>();
        Vector3 closestPoint = targetCollider.ClosestPoint(location);
        float distance = Vector3.Distance(location, closestPoint);
        
        if (distance < closestDistance)
        {
            closestDistance = distance;
            closestBallPosToTarget = new Vector2(ball.transform.position.x, ball.transform.position.z);
        }
    }

    public override void SetUp()
    {
        base.SetUp();
        maxSteps = 4;
        int currBlock = ExperimentController.Instance.Session.currentBlockNum - 1;

        if (!ball)
        {
            ball = GameObject.Find("Ball");
        }
        // ballMovement = ball.GetComponent<BallMovement>(); 
        ballMovement2026 = ball.GetComponent<BallMovement2026>();
        // ballMovement.Reset();
        ballMovement2026.Reset();

        if(outOfBoundsCollider.Count == 0)
            Debug.LogWarning("No out of bounds colliders set");


        CursorController.Instance.planeOffset = new Vector3(0.0f, -ball.transform.position.y, 0.0f);
        visBallTravelPath = GetComponent<LineRenderer>();

        //Set the renderer for pinpall path
        visBallTravelPath.startWidth = visBallTravelPath.endWidth = LINE_SIZE;

        targetScript = target.transform.GetChild(0).GetComponent<Target>();

        if (targetPosX.Count == 0 || targetPosZ.Count == 0)
        {
            //targetAngles = ExperimentController.Instance.Session.CurrentBlock.settings.GetFloatList("target_angle");
            targetPosX = ExperimentController.Instance.Session.CurrentBlock.settings.GetFloatList("target_pos_x");
            targetPosZ = ExperimentController.Instance.Session.CurrentBlock.settings.GetFloatList("target_pos_z");
        }
        targetScale = ExperimentController.Instance.Session.CurrentBlock.settings.GetFloatList("per_block_target_width")[currBlock];
        target.transform.localScale = new Vector3(targetScale * target.transform.localScale.x, targetScale * target.transform.localScale.y, target.transform.localScale.z);

        breakTime = ExperimentController.Instance.Session.CurrentBlock.settings.GetFloatList("per_block_break_time")[currBlock];
        Debug.Log("Break time " + breakTime);
        
        var blockSettings = ExperimentController.Instance.Session.CurrentBlock.settings;
        showAlert = blockSettings.ContainsKey("water_alert_message") && blockSettings.GetBool("water_alert_message");
        WaterCurrentAlert.SetActive(showAlert);

        poleOne = GameObject.Find("PoleOne");
        poleTwo = GameObject.Find("PoleTwo");

        Vector3[] vertices = target.GetComponent<MeshFilter>().mesh.vertices;
        poleOne.transform.position = target.transform.TransformPoint(vertices[0]);
        poleTwo.transform.position = target.transform.TransformPoint(vertices[vertices.Length - 1]);

        Vector2 poleOnePos = new Vector2(poleOne.transform.position.x, poleOne.transform.position.z);
        Vector2 poleTwoPos = new Vector2(poleTwo.transform.position.x, poleTwo.transform.position.z);

        targetWidth = Vector2.Distance(poleOnePos, poleTwoPos);

        if(ExperimentController.Instance.UseVR == true)
        {
            if(InputHandler.Instance.GetDominantHandString() == "RightHand")
                buttonCheck = "XRI_Right_TriggerButton";
            else
                buttonCheck = "XRI_Left_TriggerButton";
        }
        else
        {
            buttonCheck = "Fire1";
        }

        if(!water || !otherWater)
        {
            water = GameObject.Find("Water");
            otherWater = GameObject.Find("OtherWater");
        }
            

        waterSpeedJson = ExperimentController.Instance.Session.CurrentBlock.settings.GetFloatList("per_block_water_speed")[currBlock];
        // ballMovement.waterSpeed = waterSpeedJson;
        ballMovement2026.waterSpeed = waterSpeedJson;

        if (waterSurfaceAnimation == null && water != null)
            waterSurfaceAnimation = water.GetComponentInChildren<AnimatedWaterTexture>();
        if (waterSurfaceAnimation == null)
            waterSurfaceAnimation = FindObjectOfType<AnimatedWaterTexture>();
        if (waterSurfaceAnimation != null)
            waterSurfaceAnimation.SetWaterSpeed(waterSpeedJson);

        debrisSpawner = GameObject.Find("DebrisSpawner").GetComponent<DebrisSpawner>();
        debrisSpawner.speed = ExperimentController.Instance.Session.CurrentBlock.settings.GetFloatList("per_block_water_speed")[currBlock];
        debrisSpawnRate = ExperimentController.Instance.Session.CurrentBlock.settings.GetFloatList("per_block_debris_spawn_rate")[currBlock];
        debrisCount = ExperimentController.Instance.Session.CurrentBlock.settings.GetIntList("per_block_debris_count")[currBlock];
        debrisSpawner.spawnRate = debrisSpawnRate;
        debrisSpawner.debrisCount = debrisCount;

        if(waterSpeedJson >= 0)
        {
            absTurning.x = float.MinValue;
        }
        else
        {
            absTurning.x = float.MaxValue;
        }

        waterSpeed = waterSpeedJson;
        GameObject waterSurface = GameObject.Find("WaterSurface");

        waterSurface.GetComponent<Renderer>().material.SetFloat("_Speed", waterSpeed/20);

        //Adjusted water audio based on current water force
        if (waterSpeedJson != 0.0f)
        {
            waterAudio.volume = 0.5f;

            if (waterSpeedJson > 30.0f)
            {
                float forceDiff = Math.Abs(waterSpeedJson) - 30.0f;
                float pitchAdjust = forceDiff / 50.0f;

                waterAudio.pitch = 1.0f + pitchAdjust;
            }
            else if (waterSpeedJson < 30.0f)
            {
                
                float forceDiff = 30.0f - Math.Abs(waterSpeedJson);
                float pitchAdjust = forceDiff / 50.0f;

                waterAudio.pitch = 1.0f - pitchAdjust;
            }
            else
            {
                waterAudio.pitch = 1.0f;
            }
        }
        else
        {
            waterAudio.volume = 0.0f;
        }

        taskType = ExperimentController.Instance.Session.CurrentBlock.settings.GetStringList("per_block_task")[currBlock];
        if(taskType == "invisible")
        {
            GameObject plane = GameObject.Find("Plane");
            plane.transform.position = new Vector3(plane.transform.position.x, plane.transform.position.y - 0.075f, plane.transform.position.z);
        }
        invisibleTrailCard = GameObject.Find("InvisibleTrialCard");

        throwWarning.SetActive(false);
        target.SetActive(false);
    }

    float ComputeWaterForce(float waterSpeed, float objectArea, float dragCoefficient = 0.47f, float waterDensity = 1000f)
    {
        return 0.5f * dragCoefficient * waterDensity * objectArea * (waterSpeed * waterSpeed);
    }

    public override void TaskBegin()
    {

        base.TaskBegin();
        if (ExperimentController.Instance.Session.CurrentTrial == ExperimentController.Instance.Session.FirstTrial)
            cursorHasBeenPlaced = false;

        cursorIntersectionLogged = false;
        contactVelocitySamples.Clear();
        contactPositionSamples.Clear();

        // show red cursor to indicate hand position

        if (cursor)
        {
            cursor.SetActive(true);
            cursorLocked = cursorHasBeenPlaced;

            if (cursorLocked)
            {
                cursor.transform.position = placedCursorPosition;
                cursor.transform.rotation = placedCursorRotation;
                CursorController.Instance.TrackingEnabled = false;
            }
            else
            {
                CursorController.Instance.TrackingEnabled = true;

                if (ExperimentController.Instance.UseVR)
                {
                    GameObject sphere = GameObject.Find("Sphere");
                    cursor.transform.position = sphere
                        ? sphere.transform.position
                        : InputHandler.Instance.GetHandPosition();
                    cursor.transform.rotation = InputHandler.Instance.GetHandRotation();
                }
            }
        }

        if (cursor)
            redCursorPosition = cursor.transform.position;

        ball.GetComponent<MeshRenderer>().enabled = true;
        closestDistance = float.MaxValue;
        StopAllCoroutines();

        //Set time to wait before trial start
        if(taskType == "invisible")
        {
            if(isFisrtInvisible)
            {
                invisibleTrailCard.SetActive(true);
                timeToWait = 3.0f;
                isFisrtInvisible = false;
            }
            else
            {
                invisibleTrailCard.SetActive(false);
                timeToWait = 0.5f;
            }
        }
        else
        {
            invisibleTrailCard.SetActive(false);
            isFisrtInvisible = true;
            timeToWait = 0.5f;
        }

        startPos = Vector3.zero;
        endPos = Vector3.zero;
        closestToCenter = Vector3.zero;

        hitTarget = false;
        isMainBallComplete = false;
        checkBallEnd = true;
        isBreakDone = false;

        ball.transform.position = home.transform.position;
        ball.transform.rotation = Quaternion.identity;

        coroutine = null;
        // ballMovement.Reset(); 
        ballMovement2026.Reset();
        handPos.Clear();
        handPositions.Clear();
        launchVelocityTracker.Clear();
        launchSpeedTracker.Clear();
        launchAngleTracker.Clear();
        ballPos.Clear();
        ballDistToTarget.Clear();
        ballPosInTarget.Clear();
        globalBallPos.Clear();
        ballTime.Clear();
        stepTime.Clear();
        lineColor = Color.white;
        visBallTravelPath.positionCount = 0;
        visBallTravelPath.SetPositions(ballPos.ToArray());
        slowCounter = 0;

        targetScript = target.transform.GetChild(0).GetComponent<Target>();

        //Setup target position
        targetScript.ResetTarget();

        foreach (Target t in outOfBoundsCollider)
            t.ResetTarget();

        displayText.text = "";
        ballDisplayText.text = "";;

        numInBlock = ExperimentController.Instance.Session.CurrentTrial.numberInBlock - 1;

        target.transform.position = new Vector3(targetPosX[numInBlock], target.transform.position.y, targetPosZ[numInBlock]);

        breakText.text = "";
        // target.transform.position = Vector3.zero;
        // target.transform.rotation = Quaternion.Euler(0f, -targetAngles[currentTrial] + 90f, 0f);
        //float z = target.transform.position.z;
        // calculate x position based on angle
        //float x = Mathf.Tan(targetAngles[currentTrial] * Mathf.Deg2Rad) * z;    
        //currentAngle = targetAngles[currentTrial];
        currentType = ExperimentController.Instance.Session.CurrentTrial.settings.GetStringList("per_block_task")[ExperimentController.Instance.Session.currentBlockNum - 1];
        targetDistance = Vector3.Distance(target.transform.position, ball.transform.position);

        throwWarning.SetActive(false);
        UpdateScoreboardUI();

        target.SetActive(false);
    }

    private Vector3 GetMousePos()
    {

        return ExperimentController.Instance.UseVR ? InputHandler.Instance.GetSpatialPosition() : GetMouseWorldPos();
    }

    private Vector3 GetCursorScreenPercentage()
    {
        return  new Vector3(InputHandler.Instance.GetPosition().x / Screen.width, InputHandler.Instance.GetPosition().y / Screen.height, 0);
    }

    private Vector3 GetMouseWorldPos()
    {
        //Vector3 mousePos = Input.mousePosition;
        //mousePos.z = Camera.main.nearClipPlane;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        float distance;
        Plane pPlane = new Plane(plane.transform.up, ball.transform.position.y);

        if(pPlane.Raycast(ray, out distance)){
            return ray.GetPoint(distance);
        }

        return Vector3.zero;
    }

    public override bool IncrementStep()
    {    
        // check if current trial is the last in the current block
        if (ExperimentController.Instance.Session.currentTrialNum-1 == totalTrials - 1 && currentStep == maxSteps - 1)
        {
            debrisSpawner.DestroyDebris();
        }

        if(currentStep == 1 && taskType == "invisible")
        {
            ball.GetComponent<MeshRenderer>().enabled = false;
        }


        return base.IncrementStep();
    }

    public override void TaskEnd()
    {
        base.TaskEnd();
    }

    public override void LogParameters()
    {
        Session session = ExperimentController.Instance.Session;

        session.CurrentTrial.result["hand"] = "r";
        session.CurrentTrial.result["target_hit"] = targetScript.TargetHit;
        session.CurrentTrial.result["final_ball_state"] = finalBallState;
        session.CurrentTrial.result["type"] = currentType;
        session.CurrentTrial.result["target_position_x"] = target.transform.position.x;
        session.CurrentTrial.result["target_position_y"] = target.transform.position.y;
        session.CurrentTrial.result["target_position_z"] = target.transform.position.z;
        session.CurrentTrial.result["red_cursor_position_x"] = redCursorPosition.x;
        session.CurrentTrial.result["red_cursor_position_y"] = redCursorPosition.y;
        session.CurrentTrial.result["red_cursor_position_z"] = redCursorPosition.z;
        //session.CurrentTrial.result["target_angle"] = currentAngle;
        session.CurrentTrial.result["target_width"] = targetWidth;
        session.CurrentTrial.result["launch_direction"] = launchVec;
        session.CurrentTrial.result["before_launch_velocity_x"] = string.Join(",", launchVelocityTracker.Select(i => string.Format($"{i.x:F6}")));
        session.CurrentTrial.result["before_launch_velocity_z"] = string.Join(",", launchVelocityTracker.Select(i => string.Format($"{i.y:F6}")));
        session.CurrentTrial.result["before_launch_speed"] = string.Join(",", launchSpeedTracker.Select(i => string.Format($"{i:F6}")));
        session.CurrentTrial.result["before_launch_angle"] = string.Join(",", launchAngleTracker.Select(i => string.Format($"{i:F6}")));

        session.CurrentTrial.result["current_force"] = waterSpeedJson;
        session.CurrentTrial.result["water_inertia"] = waterInertia;
        session.CurrentTrial.result["water_speed_m_s"] = waterSpeed;

        session.CurrentTrial.result["launch_angle"] = Vector3.Angle(Vector3.right, launchVec);
        session.CurrentTrial.result["launch_Speed"] = throwVel.magnitude;
        session.CurrentTrial.result["slow_counter"] = slowCounter;

        session.CurrentTrial.result["ball_pos_x"] = string.Join(",", ballPos.Select(i => string.Format($"{i.x:F6}")));
        session.CurrentTrial.result["ball_pos_z"] = string.Join(",", ballPos.Select(i => string.Format($"{i.z:F6}")));
        session.CurrentTrial.result["ball_time"] = string.Join(",", ballTime.Select(i => string.Format($"{i:F6}")));
        session.CurrentTrial.result["ball_dist_from_target"] = string.Join(",", ballDistToTarget.Select(i => string.Format($"{i:F6}")));
        session.CurrentTrial.result["contact_position_x"] = string.Join(",", contactPositionSamples.Select(i => string.Format($"{i.x:F6}")));
        session.CurrentTrial.result["contact_position_y"] = string.Join(",", contactPositionSamples.Select(i => string.Format($"{i.y:F6}")));
        session.CurrentTrial.result["contact_position_z"] = string.Join(",", contactPositionSamples.Select(i => string.Format($"{i.z:F6}")));
        session.CurrentTrial.result["closest_center_ball_pos_x"] = closestToCenter.x;
        session.CurrentTrial.result["closest_center_ball_pos_z"] = closestToCenter.z;
        session.CurrentTrial.result["final_ball_pos_x"] = ballPos[ballPos.Count - 1].x;
        session.CurrentTrial.result["final_ball_pos_z"] = ballPos[ballPos.Count - 1].z;
        session.CurrentTrial.result["turning_absolute_x"] = absTurning.x;
        session.CurrentTrial.result["turning_absolute_y"] = absTurning.y;


        session.CurrentTrial.result["distance_from_target"] = closestDistance;
        session.CurrentTrial.result["min_pos_from_target_x"] = closestBallPosToTarget.x;
        session.CurrentTrial.result["min_pos_from_target_z"] = closestBallPosToTarget.y;

        session.CurrentTrial.result["total_score"] = totalScore;

        for(int i = 0; i < stepTime.Count; i++)
        {
            session.CurrentTrial.result["step_" + i + "_time"] = stepTime[i]; 
        }
    }
}
