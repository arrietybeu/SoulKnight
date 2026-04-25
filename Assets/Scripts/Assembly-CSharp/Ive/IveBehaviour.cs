using UnityEngine;
using UnityEngine.UI;

namespace Ive
{
	public abstract class IveBehaviour : MonoBehaviour
	{
		private Transform _mTransform;

		private BoxCollider _mBoxCollider;

		private Rigidbody _mRigidbody;

		private Mesh _mMesh;

		private MeshRenderer _mMeshRenderer;

		private ParticleSystem _mParticleSystem;

		private ParticleSystemRenderer _mParticleSystemRenderer;

		private ConstantForce _mConstantForce;

		private ConstantForce2D _mConstantForce2D;

		private Rigidbody2D _mRigidbody2D;

		private BoxCollider2D _mBoxCollider2D;

		private BoxCollider2D _mChildBoxCollider2D;

		private CircleCollider2D _mCircleCollider2D;

		private CircleCollider2D _mChildCircleCollider2D;

		private Canvas _mCanvas;

		private CanvasScaler _mCanvasScaler;

		private RectTransform _mRectTransform;

		private Image _mImage;

		private Text _mText;

		private Button _mButton;

		private Outline _mOutline;

		private Shadow _mShadow;

		private Animator _mAnimator;

		private AudioSource _mAudioSource;

		private Camera _mCamera;

		private SpriteRenderer _mSpriteRenderer;

		private LineRenderer _mLineRenderer;

		public Transform mTransform
		{
			get
			{
				return _mTransform ?? (_mTransform = base.transform);
			}
		}

		public BoxCollider mBoxCollider
		{
			get
			{
				return _mBoxCollider ?? (_mBoxCollider = GetComponent<BoxCollider>());
			}
		}

		public Rigidbody mRigidbody
		{
			get
			{
				return _mRigidbody ?? (_mRigidbody = GetComponent<Rigidbody>());
			}
		}

		public Mesh mMesh
		{
			get
			{
				return _mMesh ?? (_mMesh = GetComponent<MeshFilter>().mesh);
			}
		}

		public MeshRenderer mMeshRenderer
		{
			get
			{
				return _mMeshRenderer ?? (_mMeshRenderer = GetComponent<MeshRenderer>());
			}
		}

		public ParticleSystem mParticleSystem
		{
			get
			{
				return _mParticleSystem ?? (_mParticleSystem = GetComponent<ParticleSystem>());
			}
		}

		public ParticleSystemRenderer mParticleSystemRenderer
		{
			get
			{
				return _mParticleSystemRenderer ?? (_mParticleSystemRenderer = GetComponent<ParticleSystemRenderer>());
			}
		}

		public ConstantForce mConstantForce
		{
			get
			{
				return _mConstantForce ?? (_mConstantForce = GetComponent<ConstantForce>());
			}
		}

		public ConstantForce2D mConstantForce2D
		{
			get
			{
				return _mConstantForce2D ?? (_mConstantForce2D = GetComponent<ConstantForce2D>());
			}
		}

		public Rigidbody2D mRigidbody2D
		{
			get
			{
				return _mRigidbody2D ?? (_mRigidbody2D = GetComponent<Rigidbody2D>());
			}
		}

		public BoxCollider2D mBoxCollider2D
		{
			get
			{
				return _mBoxCollider2D ?? (_mBoxCollider2D = GetComponent<BoxCollider2D>());
			}
		}

		public BoxCollider2D mChildBoxCollider2D
		{
			get
			{
				return _mChildBoxCollider2D ?? (_mChildBoxCollider2D = GetComponentInChildren<BoxCollider2D>());
			}
		}

		public CircleCollider2D mCircleCollider2D
		{
			get
			{
				return _mCircleCollider2D ?? (_mCircleCollider2D = GetComponent<CircleCollider2D>());
			}
		}

		public CircleCollider2D mChildCircleCollider2D
		{
			get
			{
				return _mChildCircleCollider2D ?? (_mChildCircleCollider2D = GetComponentInChildren<CircleCollider2D>());
			}
		}

		public Canvas mCanvas
		{
			get
			{
				return _mCanvas ?? (_mCanvas = GetComponent<Canvas>());
			}
		}

		public CanvasScaler mCanvasScaler
		{
			get
			{
				return _mCanvasScaler ?? (_mCanvasScaler = GetComponent<CanvasScaler>());
			}
		}

		public RectTransform mRectTransform
		{
			get
			{
				return _mRectTransform ?? (_mRectTransform = GetComponent<RectTransform>());
			}
		}

		public Image mImage
		{
			get
			{
				return _mImage ?? (_mImage = GetComponent<Image>());
			}
		}

		public Text mText
		{
			get
			{
				return _mText ?? (_mText = GetComponent<Text>());
			}
		}

		public Button mButton
		{
			get
			{
				return _mButton ?? (_mButton = GetComponent<Button>());
			}
		}

		public Outline mOutline
		{
			get
			{
				return _mOutline ?? (_mOutline = GetComponent<Outline>());
			}
		}

		public Shadow mShadow
		{
			get
			{
				return _mShadow ?? (_mShadow = GetComponent<Shadow>());
			}
		}

		public Animator mAnimator
		{
			get
			{
				return _mAnimator ?? (_mAnimator = GetComponent<Animator>());
			}
		}

		public AudioSource mAudioSource
		{
			get
			{
				return _mAudioSource ?? (_mAudioSource = GetComponent<AudioSource>());
			}
		}

		public Camera mCamera
		{
			get
			{
				return _mCamera ?? (_mCamera = GetComponent<Camera>());
			}
		}

		public SpriteRenderer mSpriteRenderer
		{
			get
			{
				return _mSpriteRenderer ?? (_mSpriteRenderer = GetComponent<SpriteRenderer>());
			}
		}

		public LineRenderer mLineRenderer
		{
			get
			{
				return _mLineRenderer ?? (_mLineRenderer = GetComponent<LineRenderer>());
			}
		}
	}
}
