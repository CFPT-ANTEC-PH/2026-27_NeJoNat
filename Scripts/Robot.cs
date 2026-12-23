using Godot;
using System.Collections.Generic;
using System.Linq;

namespace RobotMaker.Scripts;

// Unités : 1 u = 10 cm (table 30 × 60 u = 3 m × 6 m), gravité 98 u/s² = 9,8 m/s², masses en kg.
public partial class Robot : VehicleBody3D
{
    [ExportGroup("Roues")]
    [Export] public VehicleWheel3D LeftWheel;
    [Export] public VehicleWheel3D RightWheel;
    [Export] public VehicleWheel3D FrontWheel;   // roue folle : orientée automatiquement par le code

    // Roue avant : roue folle qui pivote, ou capsule qui glisse au sol
    public enum TypeRoueAvant { RoueFolle, Glisseur }

    [ExportGroup("Roue avant")]
    [Export] public TypeRoueAvant RoueAvant = TypeRoueAvant.RoueFolle;
    [Export] public Node3D RoueFolle;
    [Export] public Node3D Glisseur;
    [Export] public float AdherenceGlisseur = 0f; // wheel_friction_slip du glisseur : 0 = glisse sans aucune accroche

    [ExportGroup("Visuel roue libre (optionnel)")]
    [Export] public Node3D CasterPivot;          // fourche qui pivote
    [Export] public Node3D CasterMesh;           // petite roue, enfant du pivot
    [Export] public float CasterSwivelSpeed = 10f;

    // Dimensions : le châssis s'allonge vers l'avant (l'arrière ne bouge pas) et s'élargit des deux côtés.
    // Tout l'avant (roue avant, supports capteurs, pare-chocs) suit le bout du châssis,
    // les roues motrices gardent leur distance au bord du châssis.
    [ExportGroup("Dimensions")]
    [Export(PropertyHint.Range, "0.7,1.6,0.05")] public float EchelleLongueur = 1f;  // 1 = taille d'origine
    [Export(PropertyHint.Range, "0.7,1.6,0.05")] public float EchelleLargeur = 1f;
    [Export(PropertyHint.Range, "0.7,1.4,0.05")] public float EchelleRoues = 1f;     // roues motrices : le châssis garde sa hauteur
    // Le robot penche vers l'avant : ses capteurs avant regardent un peu vers le sol et voient les objets bas.
    // Angle ajouté par la roue avant plus courte ; les suspensions, plus chargées à l'arrière, en reprennent environ 1°.
    // Au-delà de ~7°, les capteurs avant verraient la table à leur portée maximale (8 u) et la prendraient pour un obstacle.
    [Export(PropertyHint.Range, "0,6,0.5")] public float Inclinaison = 4f;   // degrés
    [Export] public Node3D ChassisMesh;
    [Export] public CollisionShape3D ChassisCollision;   // doit être une BoxShape3D : sert de référence de taille
    // Collisions de chaque support capteurs (boîtes) : seules celles du support choisi sont actives
    [Export] public Godot.Collections.Array<CollisionShape3D> CollisionsAvant = new();
    [Export] public Godot.Collections.Array<CollisionShape3D> CollisionsBas = new();

    [ExportGroup("Apparence")]
    [Export] public string NomRobot = "Robot";   // choisi dans le menu principal
    [Export] public Color CouleurChassis = new(0.62f, 0.81f, 0.93f);
    [Export] public Color CouleurRoues = Colors.Transparent;   // transparent = couleur d'origine du modèle

    [ExportGroup("Adhérence")]
    [Export(PropertyHint.Range, "0.2,2,0.05")] public float EchelleAdherence = 1f;  // multiplie l'adhérence des roues motrices de la scène

    // Moteur : multiplie MaxSpeed et Force réglés dans l'inspecteur
    public enum TypeMoteur { Lent, Normal, Rapide }

    [ExportGroup("Conduite")]
    [Export] public TypeMoteur Moteur = TypeMoteur.Normal;
    [Export] public float MaxSpeed = 5f;         // u/s (5 u/s = 50 cm/s)
    [Export] public float TurnFactor = 0.4f;     // part de MaxSpeed donnée à chaque roue pour tourner
    [Export] public float Acceleration = 4f;     // u/s² : montée progressive de la consigne
    [Export] public float Deceleration = 6f;     // u/s² au freinage
    [Export] public float Force = 30f;           // force max d'un moteur à la roue (kg·u/s², 30 = 3 N : petit motoréducteur)
    [Export] public float Gain = 20f;            // force par u/s d'écart entre consigne et vitesse réelle, et par kg de robot
                                                 // (proportionnel à la masse : sinon un robot léger oscille et s'emballe, un lourd traîne)
    [Export] public float GainIntegral = 20f;    // terme intégral, par kg : rattrape un retard persistant en Gain / GainIntegral = 1 s
    [Export] public float BrakeForce = 2f;       // frein de parking quand le robot est arrêté
    [Export] public float VitesseAVide = 1.3f;   // moteur à courant continu : sa force baisse avec la vitesse, nulle à VitesseAVide × MaxSpeed
    [Export(PropertyHint.Range, "0.05,1,0.05")] public float MargeRenversement = 0.25f;  // part de l'accélération latérale qui renverse le robot, à ne pas dépasser en virage
    [Export(PropertyHint.Range, "0,1,0.05")] public float GripLateral = 1f;  // 1 = les roues motrices ne glissent pas de côté (dans la limite du frottement), 0 = physique de Godot seule
    [Export] public float FrottementLateral = 1f;    // μ caoutchouc sur la table, × EchelleAdherence : au-delà, les roues glissent de côté
    [Export] public float LargeurRoues = 0.36f;      // u, largeur du modèle des roues motrices (leur collision)

    // Capteurs
    public enum TypeCapteurs { Avant, Bas }

    [ExportGroup("Capteurs")]
    [Export] public TypeCapteurs Capteurs = TypeCapteurs.Avant;
    [Export] public Node3D SupportAvant;
    [Export] public Node3D SupportBas;
    [Export] public CapteurAvant CapteurGauche;
    [Export] public CapteurAvant CapteurCentre;
    [Export] public CapteurAvant CapteurDroite;
    [Export] public bool AntiCollision = true;
    [Export] public float DistanceArret = 0.4f;  // u
    [Export(PropertyHint.Range, "0.5,8,0.25")] public float PorteeCapteurs = 3f;  // u, appliquée aux 3 capteurs avant

    // Infos utilisables partout dans le robot
    public bool ObstacleDevant => DistanceObstacle < float.PositiveInfinity;

    public float DistanceObstacle => Mathf.Min(DistanceCapteur(CapteurCentre),
        Mathf.Min(DistanceCapteur(CapteurGauche), DistanceCapteur(CapteurDroite)));

    public static float DistanceCapteur(CapteurAvant c) =>
        c != null && c.Detecte ? c.Distance : float.PositiveInfinity;

    // Réglages modifiables dans le constructeur. Sauver() les copie en quittant le constructeur,
    // et le robot de la scène de jeu les reprend à la place de ceux de l'inspecteur.
    public static readonly string[] Reglages =
    {
        nameof(NomRobot), nameof(RoueAvant), nameof(Capteurs), nameof(Moteur), nameof(CouleurChassis), nameof(CouleurRoues),
        nameof(EchelleLongueur), nameof(EchelleLargeur), nameof(EchelleRoues), nameof(EchelleAdherence),
        nameof(PorteeCapteurs), nameof(TurnFactor), nameof(DistanceArret), nameof(Pilotage), "mass",
    };

    public static Dictionary<string, Variant> Choix;

    // Réglages propres à ce robot (robot posé depuis une sauvegarde dans la carte), sinon ceux de Choix
    public Dictionary<string, Variant> Config;
    [Export] public bool AfficherNom;   // étiquette avec NomRobot au-dessus du robot (carte avec plusieurs robots)
    public Label3D Etiquette { get; private set; }

    // Mesures affichées dans la carte : remises à zéro par « Replacer » (et donc quand on déplace le robot)
    public float TempsEnMarche { get; private set; }   // s
    public float DistanceParcourue { get; private set; }   // u

    public void Sauver() => Choix = Reglages.ToDictionary(nom => nom, nom => Get(nom));

    // Carte interactive : les robots attendent « Démarrer » (gelés) pour qu'on prépare le terrain
    public static bool Arret;
    public const string Groupe = "robots";
    private Transform3D _depart;

    private float _adherenceRoueFolle, _adherenceRoues;

    // Valeurs de la scène, pour recalculer les dimensions depuis l'origine à chaque changement
    private readonly Dictionary<Node3D, Transform3D> _origines = new();
    private BoxShape3D _boxChassis;
    private Vector3 _tailleChassis, _centreMasse;
    private readonly Dictionary<CollisionShape3D, Vector3> _taillesSupports = new();   // taille d'origine des boîtes des supports
    private float _rayonRoues;
    private float _vitesseBase, _forceBase;

    private float _vitesseCible;   // u/s, avance
    private float _integraleG, _integraleD;   // terme intégral de chaque moteur (kg·u/s²)
    private float _virageCible;    // u/s, différence ajoutée/retirée à chaque roue
    private Vector3 _casterOffset; // position du pivot par rapport au centre de la roue avant

    public override void _Ready()
    {
        if (LeftWheel == null || RightWheel == null || FrontWheel == null)
        {
            GD.PushError($"{Name} : LeftWheel, RightWheel et FrontWheel doivent être assignées dans l'inspecteur.");
            SetPhysicsProcess(false);
            return;
        }

        // Sécurité : on force la bonne config des roues
        LeftWheel.UseAsTraction = true;
        RightWheel.UseAsTraction = true;
        FrontWheel.UseAsTraction = false;

        // Pas de direction "voiture" : FrontWheel.Steering est piloté par UpdateCaster
        LeftWheel.UseAsSteering = false;
        RightWheel.UseAsSteering = false;
        FrontWheel.UseAsSteering = false;

        EngineForce = 0f;
        Steering = 0f;
        Brake = 0f;

        if ((Config ?? Choix) is { } reglages)
            foreach ((string nom, Variant valeur) in reglages)
                Set(nom, valeur);

        _adherenceRoueFolle = FrontWheel.WheelFrictionSlip;
        _adherenceRoues = LeftWheel.WheelFrictionSlip;
        _vitesseBase = MaxSpeed;
        _forceBase = Force;
        CreerFormesRoues();
        PreparerDimensions();
        Appliquer();

        AddToGroup(Groupe);
        if (AfficherNom)
        {
            Etiquette = new Label3D
            {
                Text = NomRobot, Position = CenterOfMass + Vector3.Up * 1.5f, FontSize = 64, OutlineSize = 16,
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true,
            };
            AddChild(Etiquette);
        }
        _depart = GlobalTransform;
        if (Arret)
            Freeze = true;

        // Dans la scène, le pivot est placé pour une suspension au repos
        if (CasterPivot != null)
            _casterOffset = ToLocal(CasterPivot.GlobalPosition) - (FrontWheel.Position + Vector3.Down * FrontWheel.WheelRestLength);
    }

    public override void _PhysicsProcess(double delta)
    {
        // Gelé (pause, porté à la souris) : la vitesse d'un corps gelé n'est pas définie (NaN),
        // on ne pilote rien, sinon la roue folle, les moteurs et l'essieu deviennent NaN pour de bon
        if (Freeze)
        {
            LeftWheel.EngineForce = RightWheel.EngineForce = 0f;
            _vitesseCible = _virageCible = _integraleG = _integraleD = 0f;
            return;
        }

        float dt = (float)delta;
        TempsEnMarche += dt;
        DistanceParcourue += new Vector2(LinearVelocity.X, LinearVelocity.Z).Length() * dt;

        // Manuel : clavier. Auto : décidé par les capteurs (RobotAuto.cs)
        (float avance, float tourne) = Pilotage == TypePilotage.Auto
            ? CommandeAuto()
            : (Input.GetAxis("down", "up"), Input.GetAxis("right", "left"));

        // Ralentit à l'approche d'un obstacle (reculer et tourner restent possibles)
        if (AntiCollision && Capteurs == TypeCapteurs.Avant && avance > 0f)
            avance = Mathf.Min(avance, VitesseSure(DistanceObstacle, DistanceArret, PorteeCapteurs, Deceleration) / MaxSpeed);

        // Consigne lissée, en u/s (on freine plus fort qu'on accélère)
        float cible = avance * MaxSpeed;
        bool ralentit = Mathf.Abs(cible) < Mathf.Abs(_vitesseCible) || cible * _vitesseCible < 0f;
        _vitesseCible = Mathf.MoveToward(_vitesseCible, cible, (ralentit ? Deceleration : Acceleration) * dt);

        // Anti-renversement : en virage, accélération latérale = vitesse × vitesse de rotation,
        // et vitesse de rotation = 2 × virage / voie. On réduit le virage quand on va vite.
        float virageMax = MaxSpeed * TurnFactor;
        if (Mathf.Abs(_vitesseCible) > 0.01f)
            virageMax = Mathf.Min(virageMax, MargeRenversement * AccelRenversement * Voie / (2f * Mathf.Abs(_vitesseCible)));
        _virageCible = Mathf.MoveToward(_virageCible, tourne * virageMax, Acceleration * dt);

        // Conduite différentielle asservie en vitesse (comme un moteur avec encodeur) :
        // le robot freine tout seul quand on lâche, et tourne sur place sans dériver
        LeftWheel.EngineForce = ForceMoteur(LeftWheel, _vitesseCible - _virageCible, ref _integraleG, dt);
        RightWheel.EngineForce = ForceMoteur(RightWheel, _vitesseCible + _virageCible, ref _integraleD, dt);

        // Frein de parking seulement une fois arrêté, sinon il gênerait l'asservissement
        bool arrete = avance == 0f && tourne == 0f && LinearVelocity.Length() < 0.1f;
        LeftWheel.Brake = arrete ? BrakeForce : 0f;
        RightWheel.Brake = arrete ? BrakeForce : 0f;

        TenirEssieu(dt);
        SuivreRoues();

        if (RoueAvant == TypeRoueAvant.RoueFolle)
            UpdateCaster(dt);
    }

    // Vitesse maximale (u/s) pour pouvoir encore s'arrêter à distanceArret de l'obstacle
    // (v² = 2 × décélération × distance restante).
    // On planifie avec la moitié de la décélération pour garder de la marge (retard des moteurs).
    public static float VitesseSure(float distanceObstacle, float distanceArret, float portee, float deceleration)
    {
        // Distance d'arrêt plus grande que la portée : l'obstacle n'est vu qu'une fois trop près, pile à l'arrêt.
        // On garde au moins la moitié de la portée pour freiner.
        float arret = Mathf.Min(distanceArret, portee / 2f);
        return Mathf.Sqrt(deceleration * Mathf.Max(distanceObstacle - arret, 0f));
    }

    // Remet le robot là où il a été posé, à l'arrêt
    public void Replacer()
    {
        GlobalTransform = _depart;
        LinearVelocity = Vector3.Zero;
        AngularVelocity = Vector3.Zero;
        _vitesseCible = _virageCible = _integraleG = _integraleD = 0f;
        TempsEnMarche = DistanceParcourue = 0f;
        ReinitialiserAuto();
    }

    // Vrai si le robot, placé en t, rentrerait dans un autre corps (robot, objet, mur)
    public bool Chevauche(Transform3D t)
    {
        var espace = GetWorld3D().DirectSpaceState;
        foreach (CollisionShape3D forme in GetChildren().OfType<CollisionShape3D>().Where(f => !f.Disabled))
        {
            var requete = new PhysicsShapeQueryParameters3D
            {
                Shape = forme.Shape, Transform = t * forme.Transform, CollisionMask = 1,
                Exclude = new Godot.Collections.Array<Rid> { GetRid() },
            };
            if (espace.IntersectShape(requete, 1).Count > 0)
                return true;
        }
        return false;
    }

    // Déplacé à la souris : ce nouvel endroit devient son point de départ pour « Replacer »
    public void Deposer(Transform3D t)
    {
        _depart = t;
        Replacer();
        Freeze = Arret;   // reste gelé si la carte est en pause
    }

    // Rappelée par le constructeur à chaque changement de réglage
    public void Appliquer()
    {
        AppliquerChoix();
        AppliquerDimensions();

        // Rayon un peu plus petit que la roue : le cylindre ne touche pas le sol, c'est le rayon de la roue qui porte le robot
        foreach ((VehicleWheel3D roue, CollisionShape3D forme) in _formesRoues)
        {
            var cylindre = (CylinderShape3D)forme.Shape;
            cylindre.Radius = roue.WheelRadius * 0.9f;
            cylindre.Height = LargeurRoues * EchelleRoues;
        }
        SuivreRoues();

        // Inertie d'un pavé plein de la taille du robot (largeur aux roues, longueur du châssis, hauteur des roues).
        // Sinon Godot la déduit des boîtes de collision actives, et le robot tournerait autrement selon le support
        // capteurs, alors que sa masse est dans le châssis, la batterie et les moteurs.
        float w = Voie + LargeurRoues * EchelleRoues, h = 2f * LeftWheel.WheelRadius;
        float l = _boxChassis?.Size.Z ?? 2f;   // 2 u : longueur du châssis d'origine
        Inertia = Mass / 12f * new Vector3(h * h + l * l, w * w + l * l, w * w + h * h);
    }

    // Les VehicleWheel3D ne sont que des rayons vers le sol : sans ces cylindres, une roue traverserait murs et objets.
    // ponytail: roues motrices seulement, la roue avant est petite et sous le châssis
    private readonly List<(VehicleWheel3D Roue, CollisionShape3D Forme)> _formesRoues = new();

    private void CreerFormesRoues()
    {
        foreach (VehicleWheel3D roue in new[] { LeftWheel, RightWheel })
        {
            // Axe du cylindre (Y) couché sur l'axe des roues (X)
            var forme = new CollisionShape3D { Shape = new CylinderShape3D(), Basis = new Basis(Vector3.Back, Mathf.Pi / 2f) };
            AddChild(forme);
            _formesRoues.Add((roue, forme));
        }
    }

    // Godot place le nœud de chaque roue là où la suspension la met : le cylindre la suit
    private void SuivreRoues()
    {
        foreach ((VehicleWheel3D roue, CollisionShape3D forme) in _formesRoues)
            forme.Position = roue.Position;
    }

    private void AppliquerChoix()
    {
        Activer(SupportAvant, Capteurs == TypeCapteurs.Avant);
        Activer(SupportBas, Capteurs == TypeCapteurs.Bas);
        foreach (CollisionShape3D forme in CollisionsAvant)
            forme.Disabled = Capteurs != TypeCapteurs.Avant;
        foreach (CollisionShape3D forme in CollisionsBas)
            forme.Disabled = Capteurs != TypeCapteurs.Bas;

        // Le glisseur garde la suspension de FrontWheel (il porte le robot) mais n'accroche pas le sol
        Activer(RoueFolle, RoueAvant == TypeRoueAvant.RoueFolle);
        Activer(Glisseur, RoueAvant == TypeRoueAvant.Glisseur);
        FrontWheel.WheelFrictionSlip = RoueAvant == TypeRoueAvant.Glisseur ? AdherenceGlisseur : _adherenceRoueFolle;

        // Lent : même moteur, plus démultiplié (vitesse × 0,6, force ÷ 0,6). Rapide : moteur plus gros, plus de vitesse et de force.
        (float vitesse, float force) = Moteur switch { TypeMoteur.Lent => (0.6f, 1f / 0.6f), TypeMoteur.Rapide => (1.6f, 1.6f), _ => (1f, 1f) };
        MaxSpeed = _vitesseBase * vitesse;
        Force = _forceBase * force;

        LeftWheel.WheelFrictionSlip = _adherenceRoues * EchelleAdherence;
        RightWheel.WheelFrictionSlip = _adherenceRoues * EchelleAdherence;

        foreach (CapteurAvant capteur in new[] { CapteurGauche, CapteurCentre, CapteurDroite })
            if (capteur != null)
                capteur.Portee = PorteeCapteurs;

        if (ChassisMesh is GeometryInstance3D chassis)
            chassis.MaterialOverride = new StandardMaterial3D { AlbedoColor = CouleurChassis };

        // Tous les modèles 3D des roues motrices ; transparent = on remet leur matériau d'origine
        var matRoues = CouleurRoues.A > 0f ? new StandardMaterial3D { AlbedoColor = CouleurRoues } : null;
        foreach (VehicleWheel3D roue in new[] { LeftWheel, RightWheel })
            foreach (Node n in roue.FindChildren("*", nameof(MeshInstance3D), true, false))
                ((MeshInstance3D)n).MaterialOverride = matRoues;
    }

    private void PreparerDimensions()
    {
        if (ChassisCollision?.Shape is not BoxShape3D)
        {
            GD.PushWarning($"{Name} : ChassisCollision doit avoir une BoxShape3D pour pouvoir changer les dimensions.");
            return;
        }

        foreach (Node3D n in new Node3D[] { LeftWheel, RightWheel, FrontWheel, RoueFolle, Glisseur, SupportAvant, SupportBas, ChassisMesh, ChassisCollision }.Concat(CollisionsSupports))
            if (n != null)
                _origines[n] = n.Transform;

        // Contenu des supports capteurs (le modèle s'élargit, les capteurs s'écartent) et visuel des roues motrices
        _rayonRoues = LeftWheel.WheelRadius;
        foreach (Node3D support in new[] { SupportAvant, SupportBas, LeftWheel, RightWheel })
            if (support != null)
                foreach (Node enfant in support.GetChildren())
                    if (enfant is Node3D n)
                        _origines[n] = n.Transform;

        // Formes propres à ce robot, sinon tous les robots de la partie changeraient de taille ensemble
        _boxChassis = (BoxShape3D)ChassisCollision.Shape.Duplicate();
        ChassisCollision.Shape = _boxChassis;
        _tailleChassis = _boxChassis.Size;

        foreach (CollisionShape3D forme in CollisionsSupports)
        {
            if (forme.Shape is not BoxShape3D boite)
                continue;
            forme.Shape = (BoxShape3D)boite.Duplicate();
            _taillesSupports[forme] = boite.Size;
        }

        _centreMasse = CenterOfMass;
    }

    private void AppliquerDimensions()
    {
        if (_boxChassis == null)
            return;

        float allonge = _tailleChassis.Z * (EchelleLongueur - 1f);
        float elargit = _tailleChassis.X * (EchelleLargeur - 1f);

        // Châssis étiré vers l'avant : son centre avance de la moitié de l'allongement
        _boxChassis.Size = _tailleChassis + new Vector3(elargit, 0f, allonge);
        Deplacer(ChassisCollision, new Vector3(0f, 0f, allonge / 2f));

        if (ChassisMesh != null)
        {
            float centreZ = _origines[ChassisCollision].Origin.Z;
            Transform3D t = _origines[ChassisMesh];
            t.Basis = Basis.FromScale(new Vector3(EchelleLargeur, 1f, EchelleLongueur)) * t.Basis;
            t.Origin.X *= EchelleLargeur;
            t.Origin.Z = centreZ + allonge / 2f + (t.Origin.Z - centreZ) * EchelleLongueur;
            ChassisMesh.Transform = t;
        }

        // L'avant suit le bout du châssis
        foreach (Node3D n in new Node3D[] { SupportAvant, SupportBas })
            Deplacer(n, new Vector3(0f, 0f, allonge));

        // Roue avant fixée plus haut sous le châssis (roue plus courte que les roues motrices) : le nez descend de
        // empattement × tan(Inclinaison). Calculé sur l'empattement allongé, l'angle reste le même quelle que soit la longueur.
        float empattement = _origines[FrontWheel].Origin.Z - _origines[LeftWheel].Origin.Z + allonge;
        float rehausse = empattement * Mathf.Tan(Mathf.DegToRad(Inclinaison));
        foreach (Node3D n in new Node3D[] { RoueFolle, Glisseur, FrontWheel })
            Deplacer(n, new Vector3(0f, rehausse, allonge));

        // Collisions des supports : elles avancent avec eux et s'écartent comme les capteurs.
        // Les boîtes droites s'élargissent avec le châssis, celles en biais (bords du V) gardent leur taille.
        foreach ((CollisionShape3D forme, Vector3 taille) in _taillesSupports)
        {
            Transform3D t = _origines[forme];
            t.Origin.Z += allonge;
            t.Origin.X *= EchelleLargeur;
            forme.Transform = t;
            bool droite = t.Basis.IsEqualApprox(Basis.Identity);
            ((BoxShape3D)forme.Shape).Size = taille + new Vector3(droite ? elargit : 0f, 0f, 0f);
        }

        // Supports capteurs : le modèle est étiré en largeur, les capteurs gardent leur taille mais s'écartent
        foreach (Node3D support in new[] { SupportAvant, SupportBas })
        {
            if (support == null)
                continue;
            foreach (Node enfant in support.GetChildren())
            {
                if (enfant is not Node3D n || !_origines.TryGetValue(n, out Transform3D t))
                    continue;
                if (n is MeshInstance3D)
                    t.Basis = Basis.FromScale(new Vector3(EchelleLargeur, 1f, 1f)) * t.Basis;
                t.Origin.X *= EchelleLargeur;
                n.Transform = t;
            }
        }

        // Roues motrices : chacune s'écarte de la moitié de l'élargissement. Une roue plus grande
        // est fixée plus haut d'autant, pour que le châssis reste à la même hauteur du sol.
        float rayon = _rayonRoues * EchelleRoues;
        foreach (VehicleWheel3D roue in new[] { LeftWheel, RightWheel })
        {
            roue.WheelRadius = rayon;
            Deplacer(roue, new Vector3(Mathf.Sign(_origines[roue].Origin.X) * elargit / 2f, rayon - _rayonRoues, 0f));
            foreach (Node enfant in roue.GetChildren())
            {
                if (enfant is not Node3D n || !_origines.TryGetValue(n, out Transform3D t))
                    continue;
                t.Basis = Basis.FromScale(Vector3.One * EchelleRoues) * t.Basis;
                n.Transform = t;
            }
        }

        CenterOfMass = _centreMasse + new Vector3(0f, 0f, allonge / 2f);

        // Une VehicleWheel3D ne lit sa position qu'en entrant dans l'arbre : on la ressort et on la remet
        foreach (VehicleWheel3D roue in new[] { LeftWheel, RightWheel, FrontWheel })
        {
            RemoveChild(roue);
            AddChild(roue);
        }
    }

    private IEnumerable<CollisionShape3D> CollisionsSupports => CollisionsAvant.Concat(CollisionsBas).Where(c => c != null);

    private void Deplacer(Node3D noeud, Vector3 decalage)
    {
        if (noeud == null)
            return;
        Transform3D t = _origines[noeud];
        t.Origin += decalage;
        noeud.Transform = t;
    }

    // L'élément non choisi est caché et arrêté (ses capteurs ne sont plus mis à jour)
    private static void Activer(Node3D noeud, bool actif)
    {
        if (noeud == null)
            return;
        noeud.Visible = actif;
        noeud.ProcessMode = actif ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
    }

    // u, distance entre les deux roues motrices (change avec la largeur)
    private float Voie => LeftWheel.Position.DistanceTo(RightWheel.Position);

    // Une roue motrice ne glisse pas de côté : on annule la vitesse latérale du milieu de l'essieu
    // (au sol) par une impulsion. Le robot pivote alors sur ses roues motrices.
    // Nécessaire car le frottement latéral de VehicleWheel3D calcule les vitesses depuis l'origine
    // du robot (à l'arrière) au lieu de son centre de masse décalé (center_of_mass) : il pousse
    // l'essieu de côté et le robot pivotait vers l'avant en glissant.
    private void TenirEssieu(float dt)
    {
        if (GripLateral <= 0f || !(LeftWheel.IsInContact() || RightWheel.IsInContact()))
            return;

        var etat = PhysicsServer3D.BodyGetDirectState(GetRid());
        Vector3 point = (Contact(LeftWheel) + Contact(RightWheel)) / 2f - GlobalPosition;  // relatif au robot, axes du monde
        Vector3 cote = GlobalBasis.X.Normalized();
        float vLat = etat.GetVelocityAtLocalPosition(point).Dot(cote);

        // Masse « vue » par une impulsion latérale en ce point (translation + rotation)
        Vector3 r = point - etat.CenterOfMass;
        float k = etat.InverseMass + cote.Dot((etat.InverseInertiaTensor * r.Cross(cote)).Cross(r));
        // Les roues ne tiennent que μ × poids sur l'essieu : poussé de côté ou avec peu d'adhérence, le robot glisse
        float max = FrottementLateral * EchelleAdherence * Mass * GetGravity().Length() * PartPoidsEssieu * dt;
        ApplyImpulse(cote * Mathf.Clamp(-vLat / k * GripLateral, -max, max), point);
    }

    // Part du poids sur les roues motrices (le reste est sur la roue avant), d'après la position du centre de masse
    private float PartPoidsEssieu => Mathf.Clamp(
        (FrontWheel.Position.Z - CenterOfMass.Z) / (FrontWheel.Position.Z - LeftWheel.Position.Z), 0f, 1f);

    // u/s² latérale qui ferait basculer le robot : g × demi-voie / hauteur du centre de masse au-dessus du sol
    // (le sol est sous les roues motrices : centre de la roue moins son rayon)
    private float AccelRenversement =>
        GetGravity().Length() * Voie / 2f / Mathf.Max(CenterOfMass.Y - (LeftWheel.Position.Y - LeftWheel.WheelRadius), 0.01f);

    private static Vector3 Contact(VehicleWheel3D roue) =>
        roue.IsInContact() ? roue.GetContactPoint() : roue.GlobalPosition - roue.GlobalBasis.Y * (roue.WheelRestLength + roue.WheelRadius);

    // Régulation PI, comme un vrai contrôleur de moteur : le terme intégral monte tant que la roue est en retard
    // (objet à pousser, robot lourd), sinon il faudrait un retard permanent pour fournir la force
    private float ForceMoteur(VehicleWheel3D roue, float vitesseVoulue, ref float integrale, float dt)
    {
        float vitesseRoue = VitesseAuPoint(roue.GlobalPosition).Dot(GlobalBasis.Z);
        float ecart = vitesseVoulue - vitesseRoue;
        integrale = Mathf.Clamp(integrale + ecart * GainIntegral * Mass * dt, -Force, Force);   // borné : pas d'emballement si la roue est bloquée
        float force = ecart * Gain * Mass + integrale;
        // Moteur à courant continu : quand il entraîne, sa force baisse avec la vitesse. Pour freiner, il a toute sa force.
        float limite = force * vitesseRoue > 0f
            ? Force * Mathf.Max(1f - Mathf.Abs(vitesseRoue) / (VitesseAVide * MaxSpeed), 0f)
            : Force;
        return Mathf.Clamp(force, -limite, limite);
    }

    // Vitesse d'un point du robot (translation + rotation autour du centre de masse), comme la lirait un encodeur de roue.
    // Pas BodyGetDirectState : hors de l'intégration, sa vitesse n'a pas encore subi les contacts. Contre un objet
    // à pousser, elle restait à la consigne alors que le robot n'avançait qu'aux 2/3 : le moteur ne forçait pas plus.
    private Vector3 VitesseAuPoint(Vector3 pointGlobal) =>
        LinearVelocity + AngularVelocity.Cross(pointGlobal - ToGlobal(CenterOfMass));

    private void UpdateCaster(float dt)
    {
        Vector3 vitesseMonde = VitesseAuPoint(FrontWheel.GlobalPosition);
        Vector3 vitesseLocale = GlobalBasis.Inverse() * vitesseMonde;
        vitesseLocale.Y = 0f;

        float vitesse = vitesseLocale.Length();

        if (vitesse > 0.05f)
        {
            // Roue folle physique : on l'aligne sur son déplacement pour qu'elle
            // n'oppose aucune force latérale (c'est ce qui faisait basculer le robot).
            // Une roue tournée de 180° a le même axe, donc on reste dans [-90°, 90°].
            float steering = Mathf.Atan2(vitesseLocale.X, vitesseLocale.Z);
            if (steering > Mathf.Pi / 2f)
                steering -= Mathf.Pi;
            else if (steering < -Mathf.Pi / 2f)
                steering += Mathf.Pi;
            FrontWheel.Steering = steering;
        }

        if (CasterPivot == null)
            return;

        // Le pivot suit la suspension pour que la roue visuelle touche le sol
        CasterPivot.GlobalPosition = ToGlobal(FrontWheel.Position + _casterOffset);
        // Posée sur le sol : le centre de la petite roue à un rayon au-dessus du point de contact de la roue physique
        // (le modèle flottait sinon ~1 cm au-dessus du sol). Corrigé seulement en hauteur, la roue reste sous sa fourche.
        if (CasterMesh != null && FrontWheel.IsInContact())
        {
            Vector3 haut = GlobalBasis.Y.Normalized();
            Vector3 centre = FrontWheel.GetContactPoint() + haut * FrontWheel.WheelRadius;
            CasterPivot.GlobalPosition += haut * (centre - CasterMesh.GlobalPosition).Dot(haut);
        }

        if (vitesse > 0.1f)
        {
            // -90° car la roue a son axe sur Z (elle avance sur son X local)
            float angleCible = Mathf.Atan2(vitesseLocale.X, vitesseLocale.Z) - Mathf.Pi / 2f;
            Vector3 rot = CasterPivot.Rotation;
            rot.Y = Mathf.LerpAngle(rot.Y, angleCible, CasterSwivelSpeed * dt);
            CasterPivot.Rotation = rot;
        }

        // Vitesse signée le long du sens de roulement actuel de la roue (X local du pivot) :
        // tourne à l'envers en reculant, tant que la fourche n'a pas fini de pivoter
        float roulement = vitesseMonde.Dot(CasterPivot.GlobalBasis.X.Normalized());

        if (CasterMesh != null)
            CasterMesh.RotateObjectLocal(Vector3.Forward, roulement / FrontWheel.WheelRadius * dt);
    }
}
