-- MySQL dump 10.13  Distrib 8.0.43, for Win64 (x86_64)
--
-- Host: localhost    Database: smirnov
-- ------------------------------------------------------
-- Server version	9.4.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Dumping data for table `user`
--

LOCK TABLES `user` WRITE;
/*!40000 ALTER TABLE `user` DISABLE KEYS */;
INSERT INTO `user` VALUES (1,'Иванов Алексей Сергеевич','admin','8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918',1),(2,'Петрова Мария Дмитриевна','manager','6ee4a469cd4e91053847f5d3fcb61dbcc91e8f0ef10be7748da4c4a1ba382d17',3),(3,'Сидоров Николай Владимирович','tovaroved','a7064ecd6b9b87296cc05f984db3975de4e34a339ae514f94b1cfd03da34d193',2),(4,'Кузнецова Елена Павловна','kuznetsova.e','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(5,'Смирнов Андрей Викторович','smirnov.a','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(6,'Попов Дмитрий Игоревич','popov.d','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(7,'Васильев Михаил Юрьевич','vasiliev.m','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(8,'Соколов Андрей Николаевич','sokolov.a','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(9,'Михайлов Павел Андреевич','mikhailov.p','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(10,'Новиков Сергей Викторович','novikov.s','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(11,'Федоров Денис Игоревич','fedorov.d','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(12,'Морозов Александр Дмитриевич','morozov.a','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(13,'Волков Евгений Сергеевич','volkov.e','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(14,'Алексеева Ольга Борисовна','alekseeva.o','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(15,'Лебедев Артем Владимирович','lebedev.a','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(16,'Семенов Роман Олегович','semenov.r','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(17,'Яковлев Николай Павлович','yakovlev.n','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(18,'Зайцева Татьяна Сергеевна','zaitseva.t','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(19,'Орлов Борис Михайлович','orlov.b','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(20,'Виноградов Максим Игоревич','vinogradov.m','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(21,'Павлов Евгений Андреевич','pavlov','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(22,'Богданова Ирина Викторовна','bogdanova.i','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(23,'Воробьев Антон Сергеевич','vorobiev.a','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(24,'Титов Георгий Дмитриевич','titov.g','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(25,'Белова Светлана Николаевна','belova.s','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(26,'Козлов Игорь Павлович','kozlov.i','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(27,'Медведев Тимофей Юрьевич','medvedev.t','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(28,'Филатова Анна Сергеевна','filatova.a','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(29,'Сорокин Илья Владимирович','sorokin.i','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(30,'Березин Олег Борисович','berezin.o','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(31,'Тарасов Владислав Игоревич','tarasov.v','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(32,'Киселева Юлия Андреевна','kiseleva.u','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(33,'Беляков Максим Денисович','beliakov.m','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(34,'Комаров Артем Сергеевич','komarov.a','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(35,'Прокофьев Данила Павлович','prokofiev.d','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(36,'Суханова Ксения Юрьевна','suhanova.k','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(37,'Голубев Ярослав Дмитриевич','golubev.y','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(38,'Воронцов Кирилл Викторович','vorontsov.k','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(39,'Куликов Станислав Олегович','kulikov.s','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(40,'Соболев Никита Борисович','sobolev.n','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(41,'Шаповалова Алина Игоревна','shapovalova.a','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(42,'Поляков Леонид Андреевич','polyakov.l','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(43,'Карпов Герман Сергеевич','karpov.g','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(44,'Трофимова Диана Павловна','trofimova.d','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(45,'Самойлов Руслан Юрьевич','samoilov.r','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(46,'Голованов Глеб Дмитриевич','golovanov.g','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(47,'Ковалева Полина Викторовна','kovaleva.p','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(48,'Журавлев Святослав Олегович','juravlev.s','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1),(49,'Гурьева Вероника Борисовна','gurieva.v','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',2),(50,'Шестаков Захар Игоревич','shestakov.z','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',3),(51,'Березин Олег Борисович','berezin','e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855',1),(54,'Павлов Евгений Андреевич','pavlo','33eb1a48c99ce6782f4378b48579b37002cdb73c638b50aca111f2b6f4b562f7',1);
/*!40000 ALTER TABLE `user` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-11 19:08:45
