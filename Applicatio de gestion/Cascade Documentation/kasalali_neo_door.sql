-- phpMyAdmin SQL Dump
-- version 5.2.2
-- https://www.phpmyadmin.net/
--
-- Host: mysql-kasalali.alwaysdata.net
-- Generation Time: Oct 10, 2025 at 08:39 AM
-- Server version: 10.11.14-MariaDB
-- PHP Version: 7.4.33

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `kasalali_neo_door`
--

-- --------------------------------------------------------

--
-- Table structure for table `acces_log`
--

CREATE TABLE `acces_log` (
  `id_log` bigint(20) NOT NULL,
  `id_personne` int(11) DEFAULT NULL,
  `id_porte` int(11) DEFAULT NULL,
  `ts_event` timestamp NOT NULL DEFAULT current_timestamp(),
  `evenement` enum('ACCES_AUTORISE','ACCES_REFUSE','ERREUR') NOT NULL,
  `lecteur_uid` varchar(64) DEFAULT NULL,
  `details` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_bin DEFAULT NULL CHECK (json_valid(`details`))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `acces_log`
--

INSERT INTO `acces_log` (`id_log`, `id_personne`, `id_porte`, `ts_event`, `evenement`, `lecteur_uid`, `details`) VALUES
(1, 1, 1, '2025-09-16 07:55:05', 'ACCES_AUTORISE', NULL, NULL),
(2, NULL, NULL, '2025-10-07 09:33:29', 'ERREUR', NULL, '{\"type\":\"DEMANDE_URGENCE\",\"reason\":\"Test de demande d\'urgence depuis l\'interface de test\",\"timestamp\":\"2025-10-07T09:33:29.743Z\",\"source\":\"web_interface\"}'),
(3, NULL, NULL, '2025-10-07 09:56:02', 'ERREUR', NULL, '{\"type\":\"DEMANDE_URGENCE\",\"reason\":\"Demande d\'accès d\'urgence depuis la page de connexion\",\"timestamp\":\"2025-10-07T09:56:02.273Z\",\"source\":\"web_interface\"}');

-- --------------------------------------------------------

--
-- Table structure for table `droit_acces`
--

CREATE TABLE `droit_acces` (
  `id_personne` int(11) NOT NULL,
  `id_porte` int(11) NOT NULL,
  `date_debut` datetime DEFAULT NULL,
  `date_fin` datetime DEFAULT NULL,
  `cree_par` int(11) DEFAULT NULL,
  `raison` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `droit_acces`
--

INSERT INTO `droit_acces` (`id_personne`, `id_porte`, `date_debut`, `date_fin`, `cree_par`, `raison`) VALUES
(1, 1, '2025-09-16 09:52:25', NULL, 1, 'My carcosa Orthur my Finished symphony ');

-- --------------------------------------------------------

--
-- Table structure for table `eleve`
--

CREATE TABLE `eleve` (
  `id_personne` int(11) NOT NULL,
  `classe` enum('CIEL1','CIEL2','SIO1','SIO2') NOT NULL,
  `numero_etudiant` varchar(50) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `eleve`
--

INSERT INTO `eleve` (`id_personne`, `classe`, `numero_etudiant`) VALUES
(1, 'CIEL1', '6512'),
(2, 'CIEL1', NULL),
(4, 'CIEL2', NULL),
(6, 'CIEL2', NULL),
(8, 'CIEL2', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `personne`
--

CREATE TABLE `personne` (
  `id_personne` int(11) NOT NULL,
  `prenom` varchar(45) NOT NULL,
  `nom` varchar(45) NOT NULL,
  `email` varchar(100) DEFAULT NULL,
  `organisation` varchar(100) DEFAULT NULL,
  `motif_demande` varchar(512) DEFAULT NULL,
  `date_naissance` date DEFAULT NULL,
  `telephone` varchar(20) DEFAULT NULL,
  `adresse` varchar(255) DEFAULT NULL,
  `uid_carte` varchar(64) DEFAULT NULL,
  `actif` tinyint(1) NOT NULL DEFAULT 1,
  `type_personne` enum('eleve','admin','personnel','visiteur','autre') NOT NULL DEFAULT 'autre',
  `date_creation` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `personne`
--

INSERT INTO `personne` (`id_personne`, `prenom`, `nom`, `email`, `organisation`, `motif_demande`, `date_naissance`, `telephone`, `adresse`, `uid_carte`, `actif`, `type_personne`, `date_creation`) VALUES
(1, 'Jone', 'Doe', 'TheYellowGuy@gmail.com', 'Carcosa.org', 'Orthur Open the door Orthur ', '1965-09-01', '0700000000', '1st Carcosa ', '8108915468551322054149337294766834832114863705889099842860108035', 1, 'personnel', '2025-09-16 07:50:21'),
(2, 'Jean', 'Dupont', 'jean@example.com', 'Lycée Test', 'Accès laboratoire', NULL, '0601020304', NULL, NULL, 1, 'eleve', '2025-10-07 07:52:55'),
(3, 'Test', 'User', 'test@example.com', 'Test Company', 'Test d\'inscription', NULL, '0612345678', NULL, NULL, 1, 'visiteur', '2025-10-07 09:33:26'),
(4, 'Solid', 'Snake', 'solidsnake@shadowmoses.com', 'FOXHOUND', 'Kept you waiting, huh ?', NULL, '012345568', NULL, NULL, 1, 'eleve', '2025-10-07 09:46:53'),
(5, 'Big', 'Boss', 'nakedsnake@fox.com', 'Saint-Michel', 'Accès shagohod', NULL, '0612', NULL, NULL, 1, 'visiteur', '2025-10-07 09:54:26'),
(6, 'f', '', 'f@f.f', 'f corp', 'f', NULL, '50668450', NULL, NULL, 1, 'eleve', '2025-10-09 10:25:20'),
(7, 'Test', 'User', NULL, NULL, 'niveau 1', NULL, NULL, NULL, NULL, 1, 'autre', '2025-10-09 10:41:41'),
(8, 'testoff', '', 'off@q.com', 'testoff', 'test app off cmd', NULL, '0102030405', NULL, NULL, 1, 'eleve', '2025-10-09 10:51:06');

-- --------------------------------------------------------

--
-- Table structure for table `personnel`
--

CREATE TABLE `personnel` (
  `id_personne` int(11) NOT NULL,
  `est_professeur` tinyint(1) NOT NULL DEFAULT 0,
  `matiere` varchar(50) DEFAULT NULL,
  `autre_role` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `personnel`
--

INSERT INTO `personnel` (`id_personne`, `est_professeur`, `matiere`, `autre_role`) VALUES
(1, 0, 'IDK', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `personne_role`
--

CREATE TABLE `personne_role` (
  `id_personne` int(11) NOT NULL,
  `id_role` int(11) NOT NULL,
  `date_debut` date DEFAULT NULL,
  `date_fin` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `personne_role`
--

INSERT INTO `personne_role` (`id_personne`, `id_role`, `date_debut`, `date_fin`) VALUES
(1, 1, NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `porte`
--

CREATE TABLE `porte` (
  `id_porte` int(11) NOT NULL,
  `code_porte` varchar(50) NOT NULL,
  `nom` varchar(100) DEFAULT NULL,
  `emplacement` varchar(255) DEFAULT NULL,
  `description` varchar(255) DEFAULT NULL,
  `actif` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `porte`
--

INSERT INTO `porte` (`id_porte`, `code_porte`, `nom`, `emplacement`, `description`, `actif`) VALUES
(1, '64845', 'Carcosa Door', 'Orthur\'s Head', 'Cosy and feels like home', 1);

-- --------------------------------------------------------

--
-- Table structure for table `role`
--

CREATE TABLE `role` (
  `id_role` int(11) NOT NULL,
  `code_role` varchar(50) NOT NULL,
  `description` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `role`
--

INSERT INTO `role` (`id_role`, `code_role`, `description`) VALUES
(1, '15555', 'King ');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `acces_log`
--
ALTER TABLE `acces_log`
  ADD PRIMARY KEY (`id_log`),
  ADD KEY `ix_acces_log_personne` (`id_personne`),
  ADD KEY `ix_acces_log_porte` (`id_porte`);

--
-- Indexes for table `droit_acces`
--
ALTER TABLE `droit_acces`
  ADD PRIMARY KEY (`id_personne`,`id_porte`),
  ADD KEY `fk_da_porte` (`id_porte`),
  ADD KEY `fk_da_cree_par` (`cree_par`);

--
-- Indexes for table `eleve`
--
ALTER TABLE `eleve`
  ADD PRIMARY KEY (`id_personne`);

--
-- Indexes for table `personne`
--
ALTER TABLE `personne`
  ADD PRIMARY KEY (`id_personne`),
  ADD UNIQUE KEY `ux_personne_uid_carte` (`uid_carte`),
  ADD UNIQUE KEY `ux_personne_email` (`email`);

--
-- Indexes for table `personnel`
--
ALTER TABLE `personnel`
  ADD PRIMARY KEY (`id_personne`);

--
-- Indexes for table `personne_role`
--
ALTER TABLE `personne_role`
  ADD PRIMARY KEY (`id_personne`,`id_role`),
  ADD KEY `fk_pr_role` (`id_role`);

--
-- Indexes for table `porte`
--
ALTER TABLE `porte`
  ADD PRIMARY KEY (`id_porte`),
  ADD UNIQUE KEY `ux_porte_code` (`code_porte`);

--
-- Indexes for table `role`
--
ALTER TABLE `role`
  ADD PRIMARY KEY (`id_role`),
  ADD UNIQUE KEY `ux_role_code` (`code_role`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `acces_log`
--
ALTER TABLE `acces_log`
  MODIFY `id_log` bigint(20) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `personne`
--
ALTER TABLE `personne`
  MODIFY `id_personne` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `porte`
--
ALTER TABLE `porte`
  MODIFY `id_porte` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `role`
--
ALTER TABLE `role`
  MODIFY `id_role` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `acces_log`
--
ALTER TABLE `acces_log`
  ADD CONSTRAINT `fk_log_personne` FOREIGN KEY (`id_personne`) REFERENCES `personne` (`id_personne`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_log_porte` FOREIGN KEY (`id_porte`) REFERENCES `porte` (`id_porte`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Constraints for table `droit_acces`
--
ALTER TABLE `droit_acces`
  ADD CONSTRAINT `fk_da_cree_par` FOREIGN KEY (`cree_par`) REFERENCES `personne` (`id_personne`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_da_personne` FOREIGN KEY (`id_personne`) REFERENCES `personne` (`id_personne`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_da_porte` FOREIGN KEY (`id_porte`) REFERENCES `porte` (`id_porte`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `eleve`
--
ALTER TABLE `eleve`
  ADD CONSTRAINT `fk_eleve_personne` FOREIGN KEY (`id_personne`) REFERENCES `personne` (`id_personne`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `personnel`
--
ALTER TABLE `personnel`
  ADD CONSTRAINT `fk_personnel_personne` FOREIGN KEY (`id_personne`) REFERENCES `personne` (`id_personne`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `personne_role`
--
ALTER TABLE `personne_role`
  ADD CONSTRAINT `fk_pr_personne` FOREIGN KEY (`id_personne`) REFERENCES `personne` (`id_personne`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_pr_role` FOREIGN KEY (`id_role`) REFERENCES `role` (`id_role`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
