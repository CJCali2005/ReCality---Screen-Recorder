using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace ReCality
{
    public partial class recality : Form
    {

///////////////////////////////////////////////////////////////////// DÉCLARARTION DES VARIABLES /////////////////////////////////////////////////////////////////////////////////////////
        
        string savePath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);  // Chemin par défaut de la vidéo finale

        string framesPath;                                                               // Variable pour le chemin des frames

        int frameIndex = 0;                                                              // Variable pour indexer les frames qu'elles aient un ID unique

        const int FPS = 30;                                                              // Constante pour les images par seeconde

        const int BUFFER_SECONDS = 120;                                                  // Constante définissant le temps d'enregistrement en seconde

        int maxFrames = FPS * BUFFER_SECONDS;                                            // Consatante le Nombre maximum de frames à garder (le reste sera supprimer pour libérer un max d'espace)

        Queue<string> frameBuffer = new Queue<string>();                                 // liste de stockage des frames du buffer et "queue" pour faciliter la suppresion des frames en trop (dequeue

        bool isRecordingFull = false;                                                    // Booléen représentant l'état de l'enregistrement
        
        List<string> fullRecording = new List<string>();                                 // Liste des frames de l'enregistrement normal

        string ffmpegPath;                                                               // Chemin de l'outils FFmpeg

        int recordingSeconds = 0;                                                        // Représente les seconde affichés pendant l'enregisrement simple qui s'incrémente toutes les secondes

        System.Windows.Forms.Timer uiTimer = new System.Windows.Forms.Timer();           // timer affiché pendant l'enregistrement

/////////////////////////////////////////////////////////////////////// Début du programme ///////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Constructeur 
        /// </summary>
        public recality()
        {
            InitializeComponent();

            //Chemin des frames 
            framesPath = Path.Combine(Application.StartupPath, "frames");
            Directory.CreateDirectory(framesPath);

           // Chemin de l'outil ffmpeg
            ffmpegPath = ExtractFFmpeg();

            // Attribution du text "save path" au text que le label affiche 
            labelPath.Text = "Save path: " + savePath;

           // supprime tout le contenu du dossier frames path 
            foreach (var f in Directory.GetFiles(framesPath))
                File.Delete(f);

            // Définition de l'interval du timer --> règler sur 1 sec on divise ensuite par le nombre de frame souhaité par seconde
            timer1.Interval = 1000 / FPS;
            timer1.Start();

            // Définition de l'interval du timer --> règler sur 1 sec
            uiTimer.Interval = 1000;
            uiTimer.Tick += UiTimer_Tick;
            uiTimer.Start();

            // ajout du text au label représentant l'activitr du buffer
            labelStatus.Text = "● BUFFERING";
            labelStatus.ForeColor = Color.Orange;
        }

        /// <summary>
        /// Fonction servant à rechercher l'outils de conversion des frames en videos.
        /// </summary>
        /// <returns> string --> chemin du ffmpeg </returns>
        private string ExtractFFmpeg()
        {
            // On recherche le chemin vers l'exe de ffmpeg en fusionnant la position actuel et celle du fichier désiré
            string tempPath = Path.Combine(Path.GetTempPath(), "ffmpeg.exe");

            // Condition au cas ou le chemin existe pas
            if (!File.Exists(tempPath))
            {
                var assembly = Assembly.GetExecutingAssembly();

                // on fait cela dans le but d'optenir la ressource souhaité et dans le cas echeant un "NULL"
                using (var stream = assembly.GetManifestResourceStream("ReCality.ffmpeg.exe"))
                {
                    // dans le cas ou ce n'est pas trouvé (NULL) on mets un mesage d'erreur
                    if (stream == null)
                    {
                        MessageBox.Show("Erreur: ffmpeg non trouvé dans les ressources !");
                        return "";
                    }

                    // using pour s'assurer que le fichier ne se refermera pas après son ouverture et qu'on puis ensuite l'utiliser dans la boucle
                    using (var file = File.Create(tempPath))
                    {
                        // on copie le contenu stream (ffmpeg ) vers le fichier qui est créé.
                        stream.CopyTo(file);
                    }
                }
            }

            // on retourne le chemin vers le exe  de ffmpeg
            return tempPath;
        }

        /// <summary>
        /// mets à jour le compteur et le visuel pendant l'enregistrement. la fonction est appelé toutes 
        /// les secondes parce qu l'interval est défini à 1000ms
        /// </summary>
        private void UiTimer_Tick(object sender, EventArgs e)
        {

            // on verifie si un enregistrement est en cours que le start a été cliqué et pas le stop
            if (isRecordingFull)
            {
                recordingSeconds++;

                // conversion de recording second vers un format de temps genre minute seconde
                TimeSpan t = TimeSpan.FromSeconds(recordingSeconds);
                // affichage en minute secondes.
                labelStatus.Text = $"● REC {t:mm\\:ss}";
                // couleur rouge du texte
                labelStatus.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// représente le bouton start et sa se déclenche lorsque on clique dessus.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            // bouléen qui montre que l'enregistrement est en cours.
            isRecordingFull = true;
            //on vide les ancienne frames pour que sa libère l'espace et que il n'y ait pas de confusion
            fullRecording.Clear();

            // on remet le compteur à zero
            recordingSeconds = 0;

            // on affiche 00:00 au début de l'enregeistrement en rouge
            labelStatus.Text = "● REC 00:00";
            labelStatus.ForeColor = Color.Red;

            // on désactive le bouton de clip pendant l'enregistrement
            button4.Enabled = false;
            // pour montrer que l'on a désactivé le bouton on le mets en gris
            button4.BackColor = Color.Gray;
        }


        /// <summary>
        /// Représente le boutton stop
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            // on quitte la fonction si il n'y a pas d'enregistrement.
            if (!isRecordingFull)
                return;

            // On coupe l'enregistrement
            isRecordingFull = false;

            // on montre qu'on crée la vidéo en affichant saving en couleur jaune 
            labelStatus.Text = "Saving...";
            labelStatus.ForeColor = Color.Yellow;

            // on appele la fonction créate vidéo en lui indiquant la liste de toutes les frames 
            CreateVideo(fullRecording, "recording");

            // une fois que c'est arreté on montre que on repasse en mode buffer en affichant le texte en orange
            labelStatus.Text = "● BUFFERING";
            labelStatus.ForeColor = Color.Orange;

            // on réactive le bouton des clips et on le repasse en violet
            button4.Enabled = true;
            button4.BackColor = Color.Purple;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // on vérifie que le boutton sois activé sinon on quitte la fonction
            if (!button4.Enabled)
                return;

            // on indique que le'on sauvegarde en affichant "saving clip" en jaune.
            labelStatus.Text = "Saving clip...";
            labelStatus.ForeColor = Color.Yellow;


            var clip = frameBuffer.ToList();

            // on appelle la fonction CréateurVideo
            CreateVideo(clip, "clip");

            // on montre que on repasse en mode buffering en affichant buffering en orange
            labelStatus.Text = "● BUFFERING";
            labelStatus.ForeColor = Color.Orange;
        }

        /// <summary>
        /// Bouton pour permettre d'accéder a l'explorateur de fichier affin de choisir l'emplacement de l'enregistrement.
        /// </summary>
        private void button3_Click(object sender, EventArgs e)
        {
            // on attribut un nouveau dialogue dans une variable.
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                // On affiche le dialogue et on attend la confirmation par ok pour  effectuer la boucle 
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    // on mets à jour le chemin
                    savePath = dlg.SelectedPath;

                    // on affiche un temoin affin de savoir ou le fichier est déstiné à se trouver lors de l'enregistrement.
                    labelPath.Text = "Save path: " + savePath;
                }
            }
        }
         
        /// <summary>
        ///  Se déclenche 30 fois par secondes. capture 30 fois l'ecran par seconde.
        /// </summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            // On prend les dimension de l'écran principale et on les mets dans une variables
            Rectangle bounds = Screen.PrimaryScreen.Bounds;

            // création d'une image bitmap avec la hauteur et la largeur de bounds (ecran principale).
            using (Bitmap bmp = new Bitmap(bounds.Width, bounds.Height))

            // cela va nous permettre par la suite de dessiner sur lecran car le curseur n'apparait pas par defaut sur une capture d'écran 
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Capture décran copiré dans g
                g.CopyFromScreen(0, 0, 0, 0, bounds.Size);

                // on récupère la position actuelle de la souris
                var pos = Cursor.Position;

                // Onn dessine le curseur sur l'image à la position ou le vrai curseur se trouve vraiment.
                Cursors.Default.Draw(g, new Rectangle(pos, Cursors.Default.Size));

                // Crée un nom unique pour chaque image
                string path = Path.Combine(framesPath, $"frame_{frameIndex:D6}.jpg");

                // sauvegarde en jpeg 
                SaveJpeg(path, bmp, 60L);

                // On incrémente l'index de la prochaine frame
                frameIndex++;

                // ajoute l'mage dans la memoire buffer  
                frameBuffer.Enqueue(path);

                // tant que les image dans la memoires dépasse le nombres de frames necessaire pour 2 min de videos on les supprime de la listes des frames et du disque
                while (frameBuffer.Count > maxFrames)
                {
                    var old = frameBuffer.Dequeue();
                    if (File.Exists(old))
                        File.Delete(old);
                }

                // si c'est en enregistrement (start) ça ajoute dans la liste des enregistrement de "start"
                if (isRecordingFull)
                    fullRecording.Add(path);
            }
        }


        /// <summary>
        /// Enregistrer une frame (image) en JPG avec une qualité choisie
        /// </summary>
        private void SaveJpeg(string path, Bitmap bmp, long quality)
        {
            // On obtitent la liste de tout les encodeur et on prend le premier élément qui correspond au JPEG
            var encoder = ImageCodecInfo.GetImageEncoders()
                .First(c => c.FormatID == ImageFormat.Jpeg.Guid);

            // on crée un nouvel emplacement
            var encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, quality);

            // details de sauvegarde ( chemin , jpeg , qualité )
            bmp.Save(path, encoder, encoderParams);
        }


        /// <summary>
        ///  Transformer toutes les images en un fichier vidéo MP4
        /// </summary>
        private void CreateVideo(List<string> files, string prefix)
        {

            // est ce que ffmpeg existe et n'est pas vide ou null
            if (string.IsNullOrEmpty(ffmpegPath) || !File.Exists(ffmpegPath))
            {
                // cas echeant on affiche cela et on sort de la condition
                MessageBox.Show("FFmpeg introuvable !");

                return;

            }

            // on vérifie qu'il y ait des frames
            if (files.Count == 0)
                return; // sinon on sort de la fonction

            // chemin du dossier temporaire 
            string temp = Path.Combine(Application.StartupPath, "temp");

            // on supprime l'ancien dossier si il existe
            if (Directory.Exists(temp))
                Directory.Delete(temp, true);

            // on crée un dossier temp
            Directory.CreateDirectory(temp);

            // on copie chaque image dans le dossier temp
            for (int i = 0; i < files.Count; i++)
                File.Copy(files[i], Path.Combine(temp, $"frame_{i:D5}.jpg"));

            // création de nom unique pour la video
            string output = Path.Combine(
                savePath,
                $"{prefix}_{DateTime.Now:yyyyMMdd_HHmmss}.mp4"
            );

            // commande FFmpeg
            string args =
                $"-framerate {FPS} -i \"{temp}\\frame_%05d.jpg\" " + //  on idique les fps et on dit de lire les images
                "-c:v libx264 -preset ultrafast -pix_fmt yuv420p " + //  Encodae en h.264 qui est un format video ultra fast donc moins de compression et que ce soit compatible avec tout les lecteurs.
                $"\"{output}\""; // fichier final MP4

            // on configure le lancement du programme
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = ffmpegPath,
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            // on lance le programme
            using (Process p = Process.Start(psi))
                p.WaitForExit();

            // on supprime le dossier temporaire (temp).
            Directory.Delete(temp, true);
        }
    }
}