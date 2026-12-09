DROP TABLE IF EXISTS `order`;
CREATE TABLE `order` (
  `OrderId` int NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `Client` int NOT NULL,
  `User` int NOT NULL,
  `StatusOrder` int NOT NULL,
  `DateOfRegistration` date NOT NULL,
  `OrderCost` decimal(7,2) NOT NULL
) CHARACTER SET utf8mb4;

INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (1, 1, 1, 1, '15.07.2026 0:00:00', 1250,50);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (2, 2, 2, 2, '20.09.2026 0:00:00', 890,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (3, 3, 3, 2, '05.08.2026 0:00:00', 2100,75);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (4, 4, 4, 1, '12.06.2026 0:00:00', 450,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (5, 5, 5, 2, '10.09.2026 0:00:00', 3200,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (6, 6, 6, 2, '25.09.2026 0:00:00', 150,25);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (7, 7, 7, 1, '22.07.2026 0:00:00', 5600,40);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (8, 8, 8, 2, '27.09.2026 0:00:00', 120,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (9, 9, 9, 1, '14.08.2026 0:00:00', 780,90);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (10, 10, 10, 2, '30.07.2026 0:00:00', 4300,15);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (11, 11, 1, 2, '18.09.2026 0:00:00', 290,50);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (12, 12, 12, 2, '26.09.2026 0:00:00', 1100,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (13, 13, 13, 2, '09.08.2026 0:00:00', 340,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (14, 14, 14, 1, '05.07.2026 0:00:00', 950,20);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (15, 15, 15, 1, '28.06.2026 0:00:00', 670,80);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (16, 16, 16, 2, '22.09.2026 0:00:00', 2200,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (17, 17, 17, 2, '19.08.2026 0:00:00', 50,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (18, 18, 18, 2, '28.09.2026 0:00:00', 1540,30);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (19, 19, 19, 2, '11.07.2026 0:00:00', 89,99);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (20, 20, 20, 2, '25.08.2026 0:00:00', 310,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (21, 21, 21, 2, '15.09.2026 0:00:00', 4450,60);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (22, 22, 22, 2, '27.09.2026 0:00:00', 75,50);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (23, 23, 23, 1, '28.07.2026 0:00:00', 1800,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (24, 24, 24, 1, '12.08.2026 0:00:00', 230,10);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (25, 25, 25, 1, '20.06.2026 0:00:00', 990,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (26, 26, 26, 2, '19.09.2026 0:00:00', 600,45);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (27, 27, 27, 2, '08.07.2026 0:00:00', 1340,20);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (28, 28, 28, 2, '24.09.2026 0:00:00', 45,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (29, 29, 29, 2, '30.08.2026 0:00:00', 2750,80);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (30, 30, 30, 2, '18.07.2026 0:00:00', 110,90);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (31, 31, 31, 2, '21.09.2026 0:00:00', 330,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (32, 32, 32, 2, '28.09.2026 0:00:00', 520,25);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (33, 33, 33, 2, '03.08.2026 0:00:00', 1900,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (34, 34, 34, 2, '25.07.2026 0:00:00', 85,30);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (35, 35, 35, 2, '17.09.2026 0:00:00', 160,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (36, 36, 2, 2, '22.08.2026 0:00:00', 2450,70);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (37, 37, 37, 1, '15.06.2026 0:00:00', 300,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (38, 38, 38, 2, '27.09.2026 0:00:00', 770,40);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (39, 39, 39, 1, '14.07.2026 0:00:00', 1200,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (40, 40, 40, 2, '17.08.2026 0:00:00', 410,60);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (41, 41, 41, 2, '14.09.2026 0:00:00', 90,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (42, 42, 42, 2, '31.07.2026 0:00:00', 3600,10);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (43, 43, 43, 2, '28.09.2026 0:00:00', 25,50);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (44, 44, 44, 2, '08.08.2026 0:00:00', 140,80);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (45, 45, 45, 2, '23.09.2026 0:00:00', 2800,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (46, 46, 46, 2, '20.07.2026 0:00:00', 55,20);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (47, 47, 47, 2, '28.08.2026 0:00:00', 1150,35);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (48, 48, 48, 2, '25.09.2026 0:00:00', 65,00);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (49, 49, 49, 2, '02.07.2026 0:00:00', 99,90);
INSERT INTO `order` (`OrderId`, `Client`, `User`, `StatusOrder`, `DateOfRegistration`, `OrderCost`) VALUES (50, 50, 50, 2, '16.09.2026 0:00:00', 210,00);
