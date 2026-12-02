using Racing.Cameras;
using Racing.Inputs;
using Racing.Vehicles;
using Racing.Vehicles.Dynamics;
using Racing.Vehicles.Stats;
using UnityEngine;
using UnityEngine.Serialization;

namespace Racing.Players
{
    /// <summary>
    /// Local player: owns the controlled Car, the CarCameraRig and the input source.
    /// </summary>
    public sealed class Player : MonoBehaviour
    {
        [FormerlySerializedAs("vehicle")]
        [SerializeField] CarController controller;
        [SerializeField] CarCameraRig cameraRig;
        [Tooltip("0 rolls a random seed. Set a value to test the same car repeatedly.")]
        [SerializeField] uint carSeed;
        [Tooltip("Optional. Uses the built-in defaults when empty.")]
        [SerializeField] CarStatRanges statRanges;

        PlayerCarInput playerInput;

        public Car Car { get; private set; }
        public CarController Controller => controller;
        public CarCameraRig CameraRig => cameraRig;
        public ICarInput CarInput => playerInput;

        /// <summary>Assigns the car and camera when the player is created from code. Call before Start.</summary>
        public void Bind(CarController controller, CarCameraRig cameraRig)
        {
            this.controller = controller;
            this.cameraRig = cameraRig;
        }

        void Start()
        {
            if (controller == null)
            {
                Debug.LogError($"{name}: no CarController assigned.", this);
                enabled = false;
                return;
            }

            uint seed = carSeed != 0 ? carSeed : (uint)Random.Range(1, int.MaxValue);
            Car = new Car(seed, statRanges);
            playerInput = new PlayerCarInput();
            controller.Initialize(Car, playerInput);

            if (!controller.TryGetComponent(out CarPaint paint))
                paint = controller.gameObject.AddComponent<CarPaint>();
            paint.Apply(Car.PaintColor);

            if (cameraRig != null)
                cameraRig.SetTarget(controller);

            Debug.Log($"Car seed {seed}: {Car.Stats}", this);
        }

        void OnDestroy() => playerInput?.Dispose();
    }
}
