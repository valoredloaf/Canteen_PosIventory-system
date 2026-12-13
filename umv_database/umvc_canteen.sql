-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 13, 2026 at 03:49 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `umvc_canteen`
--

-- --------------------------------------------------------

--
-- Table structure for table `activitylog`
--

CREATE TABLE `activitylog` (
  `LogId` int(11) NOT NULL,
  `UserId` int(11) DEFAULT NULL,
  `Action` varchar(100) NOT NULL,
  `Details` varchar(500) DEFAULT NULL,
  `LogDate` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `activitylog`
--

INSERT INTO `activitylog` (`LogId`, `UserId`, `Action`, `Details`, `LogDate`) VALUES
(1, 1, 'Add Products', 'Encoded opening product list and stock', '2026-12-01 06:00:00'),
(2, 1, 'Create Purchase Order', 'Created PO-20261201-001', '2026-12-01 08:00:00'),
(3, 1, 'Sale', 'Completed RC-20261201-0001, total 90.00', '2026-12-01 10:04:00'),
(4, 1, 'Sale', 'Completed RC-20261201-0002, total 60.00', '2026-12-01 12:09:00'),
(5, 1, 'Sale', 'Completed RC-20261201-0003, total 101.00', '2026-12-01 13:41:00'),
(6, 1, 'Sale', 'Completed RC-20261201-0004, total 75.00', '2026-12-01 14:06:00'),
(7, 1, 'Receive Purchase Order', 'Received PO-20261201-001', '2026-12-02 07:15:00'),
(8, 1, 'Create Purchase Order', 'Created PO-20261202-002', '2026-12-02 08:30:00'),
(9, 1, 'Sale', 'Completed RC-20261202-0001, total 45.00', '2026-12-02 10:05:00'),
(10, 1, 'Sale', 'Completed RC-20261202-0002, total 110.00', '2026-12-02 10:58:00'),
(11, 1, 'Sale', 'Completed RC-20261202-0003, total 15.00', '2026-12-02 12:37:00'),
(12, 1, 'Sale', 'Completed RC-20261202-0004, total 230.00', '2026-12-02 14:13:00'),
(13, 1, 'Receive Purchase Order', 'Received PO-20261202-002', '2026-12-03 07:30:00'),
(14, 1, 'Sale', 'Completed RC-20261203-0001, total 67.00', '2026-12-03 10:15:00'),
(15, 1, 'Sale', 'Completed RC-20261203-0002, total 120.00', '2026-12-03 10:35:00'),
(16, 1, 'Sale', 'Completed RC-20261203-0003, total 20.00', '2026-12-03 13:03:00'),
(17, 1, 'Void Sale', 'Voided RC-20261203-0003: Wrong item entered', '2026-12-03 13:09:00'),
(18, 1, 'Sale', 'Completed RC-20261203-0004, total 42.00', '2026-12-03 13:26:00'),
(19, 1, 'Create Purchase Order', 'Created PO-20261204-003', '2026-12-04 09:00:00'),
(20, 1, 'Sale', 'Completed RC-20261204-0001, total 45.00', '2026-12-04 10:36:00'),
(21, 1, 'Sale', 'Completed RC-20261204-0002, total 100.00', '2026-12-04 11:40:00'),
(22, 1, 'Sale', 'Completed RC-20261204-0003, total 35.00', '2026-12-04 14:07:00'),
(23, 1, 'Sale', 'Completed RC-20261204-0004, total 175.00', '2026-12-04 15:37:00'),
(24, 1, 'Stock Out', 'Cheese Sandwich: -2 (Spoiled bread)', '2026-12-04 16:00:00'),
(25, 1, 'Receive Purchase Order', 'Received PO-20261204-003', '2026-12-07 07:20:00'),
(26, 1, 'Sale', 'Completed RC-20261207-0001, total 130.00', '2026-12-07 10:14:00'),
(27, 1, 'Sale', 'Completed RC-20261207-0002, total 130.00', '2026-12-07 10:35:00'),
(28, 1, 'Sale', 'Completed RC-20261207-0003, total 74.00', '2026-12-07 11:18:00'),
(29, 1, 'Sale', 'Completed RC-20261207-0004, total 20.00', '2026-12-07 14:25:00'),
(30, 1, 'Create Purchase Order', 'Created PO-20261208-004', '2026-12-08 10:00:00'),
(31, 1, 'Cancel Purchase Order', 'Cancelled PO-20261208-004', '2026-12-08 13:00:00'),
(32, 1, 'Sale', 'Completed RC-20261208-0001, total 95.00', '2026-12-08 13:09:00'),
(33, 1, 'Sale', 'Completed RC-20261208-0002, total 165.00', '2026-12-08 14:07:00'),
(34, 1, 'Sale', 'Completed RC-20261208-0003, total 115.00', '2026-12-08 14:19:00'),
(35, 1, 'Sale', 'Completed RC-20261208-0004, total 30.00', '2026-12-08 14:52:00'),
(36, 1, 'Stock Out', 'Banana Cue: -3 (Unsold, past freshness)', '2026-12-08 16:00:00'),
(37, 1, 'Sale', 'Completed RC-20261209-0001, total 160.00', '2026-12-09 10:37:00'),
(38, 1, 'Refund Sale', 'Refunded RC-20261209-0001: Customer returned unopened item', '2026-12-09 10:43:00'),
(39, 1, 'Sale', 'Completed RC-20261209-0002, total 40.00', '2026-12-09 11:23:00'),
(40, 1, 'Sale', 'Completed RC-20261209-0003, total 135.00', '2026-12-09 14:40:00'),
(41, 1, 'Sale', 'Completed RC-20261209-0004, total 225.00', '2026-12-09 15:11:00'),
(42, 1, 'Sale', 'Completed RC-20261210-0001, total 120.00', '2026-12-10 10:35:00'),
(43, 1, 'Sale', 'Completed RC-20261210-0002, total 165.00', '2026-12-10 14:03:00'),
(44, 1, 'Sale', 'Completed RC-20261210-0003, total 75.00', '2026-12-10 14:13:00'),
(45, 1, 'Sale', 'Completed RC-20261210-0004, total 45.00', '2026-12-10 15:04:00'),
(46, 1, 'Create Purchase Order', 'Created PO-20261210-005', '2026-12-10 16:00:00'),
(47, 1, 'Sale', 'Completed RC-20261211-0001, total 60.00', '2026-12-11 12:29:00'),
(48, 1, 'Sale', 'Completed RC-20261211-0002, total 50.00', '2026-12-11 13:43:00'),
(49, 1, 'Sale', 'Completed RC-20261211-0003, total 75.00', '2026-12-11 14:27:00'),
(50, 1, 'Sale', 'Completed RC-20261211-0004, total 20.00', '2026-12-11 14:59:00'),
(51, 1, 'Stock Adjustment', 'Ballpen (Black): -1 (Physical count correction)', '2026-12-11 16:00:00'),
(52, 1, 'Create Purchase Order', 'Created PO-20261211-006', '2026-12-11 16:30:00');

-- --------------------------------------------------------

--
-- Table structure for table `productcategories`
--

CREATE TABLE `productcategories` (
  `CategoryId` int(11) NOT NULL,
  `CategoryName` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `productcategories`
--

INSERT INTO `productcategories` (`CategoryId`, `CategoryName`) VALUES
(3, 'Beverages'),
(4, 'Desserts'),
(1, 'Meals'),
(5, 'School Supplies'),
(2, 'Snacks');

-- --------------------------------------------------------

--
-- Table structure for table `products`
--

CREATE TABLE `products` (
  `ProductId` int(11) NOT NULL,
  `ProductCode` varchar(30) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Description` varchar(255) DEFAULT NULL,
  `CategoryId` int(11) NOT NULL,
  `UnitPrice` decimal(10,2) NOT NULL CHECK (`UnitPrice` >= 0),
  `CostPrice` decimal(10,2) NOT NULL CHECK (`CostPrice` >= 0),
  `StockQuantity` int(11) NOT NULL DEFAULT 0 CHECK (`StockQuantity` >= 0),
  `CriticalLevel` int(11) NOT NULL DEFAULT 5 CHECK (`CriticalLevel` >= 0),
  `ImagePath` varchar(260) DEFAULT NULL,
  `IsActive` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `products`
--

INSERT INTO `products` (`ProductId`, `ProductCode`, `Name`, `Description`, `CategoryId`, `UnitPrice`, `CostPrice`, `StockQuantity`, `CriticalLevel`, `ImagePath`, `IsActive`) VALUES
(1, 'MEAL001', 'Chicken Adobo w/ Rice', 'Rice meal', 1, 55.00, 38.00, 30, 8, NULL, 1),
(2, 'SNK001', 'Piattos', 'Chips 40g', 2, 20.00, 15.00, 50, 10, NULL, 1),
(3, 'BEV001', 'Bottled Water 500ml', 'Mineral water', 3, 15.00, 9.00, 60, 12, NULL, 1),
(4, 'MEAL002', 'Pork Sisig w/ Rice', 'Rice meal', 1, 60.00, 42.00, 25, 8, NULL, 1),
(5, 'MEAL003', 'Beef Tapa w/ Rice and Egg', 'Silog meal', 1, 65.00, 46.00, 6, 8, NULL, 1),
(6, 'MEAL004', 'Pancit Canton', 'Stir-fried noodles, single serving', 1, 35.00, 22.00, 20, 6, NULL, 1),
(7, 'SNK002', 'Nova', 'Multigrain chips 40g', 2, 20.00, 15.00, 45, 10, NULL, 1),
(8, 'SNK003', 'Cheese Sandwich', 'Freshly made', 2, 25.00, 16.00, 4, 5, NULL, 1),
(9, 'SNK004', 'Siomai (4 pcs)', 'Pork siomai with sauce', 2, 30.00, 19.00, 35, 10, NULL, 1),
(10, 'BEV002', 'Iced Tea 16oz', 'House-blend iced tea', 3, 20.00, 10.00, 40, 10, NULL, 1),
(11, 'BEV003', 'Coke Mismo 295ml', 'Softdrink', 3, 20.00, 15.00, 48, 12, NULL, 1),
(12, 'BEV004', 'Chocolate Drink 250ml', 'Tetra pack', 3, 25.00, 18.00, 0, 10, NULL, 1),
(13, 'DES001', 'Banana Cue', 'Per stick', 4, 15.00, 9.00, 21, 5, NULL, 1),
(14, 'DES002', 'Leche Flan', 'Per slice', 4, 30.00, 20.00, 12, 5, NULL, 1),
(15, 'SUP001', 'Ballpen (Black)', '0.5mm', 5, 12.00, 8.00, 109, 20, NULL, 1),
(16, 'SUP002', 'Yellow Pad', '80 leaves', 5, 45.00, 34.00, 18, 5, NULL, 1);

-- --------------------------------------------------------

--
-- Table structure for table `purchaseorderitems`
--

CREATE TABLE `purchaseorderitems` (
  `PurchaseOrderItemId` int(11) NOT NULL,
  `PurchaseOrderId` int(11) NOT NULL,
  `ProductId` int(11) NOT NULL,
  `Quantity` int(11) NOT NULL CHECK (`Quantity` > 0),
  `UnitCost` decimal(10,2) NOT NULL CHECK (`UnitCost` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `purchaseorderitems`
--

INSERT INTO `purchaseorderitems` (`PurchaseOrderItemId`, `PurchaseOrderId`, `ProductId`, `Quantity`, `UnitCost`) VALUES
(1, 1, 1, 20, 38.00),
(2, 1, 4, 20, 42.00),
(3, 1, 6, 15, 22.00),
(4, 2, 3, 24, 9.00),
(5, 2, 10, 20, 10.00),
(6, 2, 11, 24, 15.00),
(7, 3, 2, 30, 15.00),
(8, 3, 7, 30, 15.00),
(9, 4, 15, 50, 8.00),
(10, 4, 16, 10, 34.00),
(11, 5, 12, 48, 18.00),
(12, 5, 3, 24, 9.00),
(13, 6, 5, 20, 46.00),
(14, 6, 8, 15, 16.00),
(15, 7, 15, 20, 8.00);

-- --------------------------------------------------------

--
-- Table structure for table `purchaseorders`
--

CREATE TABLE `purchaseorders` (
  `PurchaseOrderId` int(11) NOT NULL,
  `PoNumber` varchar(30) NOT NULL,
  `SupplierId` int(11) NOT NULL,
  `CreatedById` int(11) NOT NULL,
  `OrderDate` datetime NOT NULL DEFAULT current_timestamp(),
  `Status` varchar(20) NOT NULL DEFAULT 'Pending' CHECK (`Status` in ('Pending','Received','Cancelled')),
  `ReceivedById` int(11) DEFAULT NULL,
  `ReceivedDate` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `purchaseorders`
--

INSERT INTO `purchaseorders` (`PurchaseOrderId`, `PoNumber`, `SupplierId`, `CreatedById`, `OrderDate`, `Status`, `ReceivedById`, `ReceivedDate`) VALUES
(1, 'PO-20261201-001', 2, 1, '2026-12-01 08:00:00', 'Received', 1, '2026-12-02 07:15:00'),
(2, 'PO-20261202-002', 3, 1, '2026-12-02 08:30:00', 'Received', 1, '2026-12-03 07:30:00'),
(3, 'PO-20261204-003', 1, 1, '2026-12-04 09:00:00', 'Received', 1, '2026-12-07 07:20:00'),
(4, 'PO-20261208-004', 4, 1, '2026-12-08 10:00:00', 'Cancelled', NULL, NULL),
(5, 'PO-20261210-005', 3, 1, '2026-12-10 16:00:00', 'Pending', NULL, NULL),
(6, 'PO-20261211-006', 2, 1, '2026-12-11 16:30:00', 'Pending', NULL, NULL),
(7, 'PO-20261213223239', 4, 1, '2026-12-13 22:32:39', 'Received', 1, '2026-12-13 22:32:49');

-- --------------------------------------------------------

--
-- Table structure for table `roles`
--

CREATE TABLE `roles` (
  `RoleId` int(11) NOT NULL,
  `RoleName` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `roles`
--

INSERT INTO `roles` (`RoleId`, `RoleName`) VALUES
(1, 'Admin'),
(2, 'Cashier');

-- --------------------------------------------------------

--
-- Table structure for table `stockmovements`
--

CREATE TABLE `stockmovements` (
  `StockMovementId` int(11) NOT NULL,
  `ProductId` int(11) NOT NULL,
  `MovementType` varchar(20) NOT NULL CHECK (`MovementType` in ('StockIn','StockOut','Adjustment','Sale','Void')),
  `Quantity` int(11) NOT NULL,
  `Reason` varchar(255) DEFAULT NULL,
  `SupplierId` int(11) DEFAULT NULL,
  `UserId` int(11) NOT NULL,
  `MovementDate` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `stockmovements`
--

INSERT INTO `stockmovements` (`StockMovementId`, `ProductId`, `MovementType`, `Quantity`, `Reason`, `SupplierId`, `UserId`, `MovementDate`) VALUES
(1, 1, 'StockIn', 17, 'Opening stock', 2, 1, '2026-12-01 06:00:00'),
(2, 2, 'StockIn', 24, 'Opening stock', 1, 1, '2026-12-01 06:00:00'),
(3, 3, 'StockIn', 48, 'Opening stock', 3, 1, '2026-12-01 06:00:00'),
(4, 4, 'StockIn', 9, 'Opening stock', 2, 1, '2026-12-01 06:00:00'),
(5, 5, 'StockIn', 10, 'Opening stock', 2, 1, '2026-12-01 06:00:00'),
(6, 6, 'StockIn', 8, 'Opening stock', 2, 1, '2026-12-01 06:00:00'),
(7, 7, 'StockIn', 18, 'Opening stock', 1, 1, '2026-12-01 06:00:00'),
(8, 8, 'StockIn', 16, 'Opening stock', 1, 1, '2026-12-01 06:00:00'),
(9, 9, 'StockIn', 44, 'Opening stock', 1, 1, '2026-12-01 06:00:00'),
(10, 10, 'StockIn', 29, 'Opening stock', 3, 1, '2026-12-01 06:00:00'),
(11, 11, 'StockIn', 30, 'Opening stock', 3, 1, '2026-12-01 06:00:00'),
(12, 12, 'StockIn', 16, 'Opening stock', 3, 1, '2026-12-01 06:00:00'),
(13, 13, 'StockIn', 35, 'Opening stock', 2, 1, '2026-12-01 06:00:00'),
(14, 14, 'StockIn', 15, 'Opening stock', 2, 1, '2026-12-01 06:00:00'),
(15, 15, 'StockIn', 88, 'Opening stock', 4, 1, '2026-12-01 06:00:00'),
(16, 16, 'StockIn', 23, 'Opening stock', 4, 1, '2026-12-01 06:00:00'),
(17, 12, 'Sale', -1, 'Sale RC-20261201-0001', NULL, 1, '2026-12-01 10:04:00'),
(18, 5, 'Sale', -1, 'Sale RC-20261201-0001', NULL, 1, '2026-12-01 10:04:00'),
(19, 10, 'Sale', -3, 'Sale RC-20261201-0002', NULL, 1, '2026-12-01 12:09:00'),
(20, 15, 'Sale', -3, 'Sale RC-20261201-0003', NULL, 1, '2026-12-01 13:41:00'),
(21, 5, 'Sale', -1, 'Sale RC-20261201-0003', NULL, 1, '2026-12-01 13:41:00'),
(22, 14, 'Sale', -1, 'Sale RC-20261201-0004', NULL, 1, '2026-12-01 14:06:00'),
(23, 3, 'Sale', -1, 'Sale RC-20261201-0004', NULL, 1, '2026-12-01 14:06:00'),
(24, 13, 'Sale', -2, 'Sale RC-20261201-0004', NULL, 1, '2026-12-01 14:06:00'),
(25, 1, 'StockIn', 20, 'Received PO-20261201-001', 2, 1, '2026-12-02 07:15:00'),
(26, 4, 'StockIn', 20, 'Received PO-20261201-001', 2, 1, '2026-12-02 07:15:00'),
(27, 6, 'StockIn', 15, 'Received PO-20261201-001', 2, 1, '2026-12-02 07:15:00'),
(28, 3, 'Sale', -3, 'Sale RC-20261202-0001', NULL, 1, '2026-12-02 10:05:00'),
(29, 12, 'Sale', -2, 'Sale RC-20261202-0002', NULL, 1, '2026-12-02 10:58:00'),
(30, 10, 'Sale', -3, 'Sale RC-20261202-0002', NULL, 1, '2026-12-02 10:58:00'),
(31, 3, 'Sale', -1, 'Sale RC-20261202-0003', NULL, 1, '2026-12-02 12:37:00'),
(32, 3, 'Sale', -1, 'Sale RC-20261202-0004', NULL, 1, '2026-12-02 14:13:00'),
(33, 1, 'Sale', -3, 'Sale RC-20261202-0004', NULL, 1, '2026-12-02 14:13:00'),
(34, 12, 'Sale', -2, 'Sale RC-20261202-0004', NULL, 1, '2026-12-02 14:13:00'),
(35, 3, 'StockIn', 24, 'Received PO-20261202-002', 3, 1, '2026-12-03 07:30:00'),
(36, 10, 'StockIn', 20, 'Received PO-20261202-002', 3, 1, '2026-12-03 07:30:00'),
(37, 11, 'StockIn', 24, 'Received PO-20261202-002', 3, 1, '2026-12-03 07:30:00'),
(38, 13, 'Sale', -1, 'Sale RC-20261203-0001', NULL, 1, '2026-12-03 10:15:00'),
(39, 15, 'Sale', -1, 'Sale RC-20261203-0001', NULL, 1, '2026-12-03 10:15:00'),
(40, 11, 'Sale', -2, 'Sale RC-20261203-0001', NULL, 1, '2026-12-03 10:15:00'),
(41, 4, 'Sale', -2, 'Sale RC-20261203-0002', NULL, 1, '2026-12-03 10:35:00'),
(42, 10, 'Sale', -1, 'Sale RC-20261203-0003', NULL, 1, '2026-12-03 13:03:00'),
(43, 10, 'Void', 1, 'Voided RC-20261203-0003: Wrong item entered', NULL, 1, '2026-12-03 13:09:00'),
(44, 13, 'Sale', -2, 'Sale RC-20261203-0004', NULL, 1, '2026-12-03 13:26:00'),
(45, 15, 'Sale', -1, 'Sale RC-20261203-0004', NULL, 1, '2026-12-03 13:26:00'),
(46, 13, 'Sale', -1, 'Sale RC-20261204-0001', NULL, 1, '2026-12-04 10:36:00'),
(47, 9, 'Sale', -1, 'Sale RC-20261204-0001', NULL, 1, '2026-12-04 10:36:00'),
(48, 9, 'Sale', -1, 'Sale RC-20261204-0002', NULL, 1, '2026-12-04 11:40:00'),
(49, 12, 'Sale', -2, 'Sale RC-20261204-0002', NULL, 1, '2026-12-04 11:40:00'),
(50, 7, 'Sale', -1, 'Sale RC-20261204-0002', NULL, 1, '2026-12-04 11:40:00'),
(51, 6, 'Sale', -1, 'Sale RC-20261204-0003', NULL, 1, '2026-12-04 14:07:00'),
(52, 8, 'Sale', -3, 'Sale RC-20261204-0004', NULL, 1, '2026-12-04 15:37:00'),
(53, 1, 'Sale', -1, 'Sale RC-20261204-0004', NULL, 1, '2026-12-04 15:37:00'),
(54, 16, 'Sale', -1, 'Sale RC-20261204-0004', NULL, 1, '2026-12-04 15:37:00'),
(55, 8, 'StockOut', -2, 'Spoiled bread', NULL, 1, '2026-12-04 16:00:00'),
(56, 2, 'StockIn', 30, 'Received PO-20261204-003', 1, 1, '2026-12-07 07:20:00'),
(57, 7, 'StockIn', 30, 'Received PO-20261204-003', 1, 1, '2026-12-07 07:20:00'),
(58, 5, 'Sale', -2, 'Sale RC-20261207-0001', NULL, 1, '2026-12-07 10:14:00'),
(59, 11, 'Sale', -3, 'Sale RC-20261207-0002', NULL, 1, '2026-12-07 10:35:00'),
(60, 3, 'Sale', -3, 'Sale RC-20261207-0002', NULL, 1, '2026-12-07 10:35:00'),
(61, 12, 'Sale', -1, 'Sale RC-20261207-0002', NULL, 1, '2026-12-07 10:35:00'),
(62, 13, 'Sale', -2, 'Sale RC-20261207-0003', NULL, 1, '2026-12-07 11:18:00'),
(63, 7, 'Sale', -1, 'Sale RC-20261207-0003', NULL, 1, '2026-12-07 11:18:00'),
(64, 15, 'Sale', -2, 'Sale RC-20261207-0003', NULL, 1, '2026-12-07 11:18:00'),
(65, 7, 'Sale', -1, 'Sale RC-20261207-0004', NULL, 1, '2026-12-07 14:25:00'),
(66, 6, 'Sale', -1, 'Sale RC-20261208-0001', NULL, 1, '2026-12-08 13:09:00'),
(67, 2, 'Sale', -3, 'Sale RC-20261208-0001', NULL, 1, '2026-12-08 13:09:00'),
(68, 1, 'Sale', -3, 'Sale RC-20261208-0002', NULL, 1, '2026-12-08 14:07:00'),
(69, 4, 'Sale', -1, 'Sale RC-20261208-0003', NULL, 1, '2026-12-08 14:19:00'),
(70, 6, 'Sale', -1, 'Sale RC-20261208-0003', NULL, 1, '2026-12-08 14:19:00'),
(71, 10, 'Sale', -1, 'Sale RC-20261208-0003', NULL, 1, '2026-12-08 14:19:00'),
(72, 9, 'Sale', -1, 'Sale RC-20261208-0004', NULL, 1, '2026-12-08 14:52:00'),
(73, 13, 'StockOut', -3, 'Unsold, past freshness', NULL, 1, '2026-12-08 16:00:00'),
(74, 4, 'Sale', -2, 'Sale RC-20261209-0001', NULL, 1, '2026-12-09 10:37:00'),
(75, 2, 'Sale', -2, 'Sale RC-20261209-0001', NULL, 1, '2026-12-09 10:37:00'),
(76, 4, 'Void', 2, 'Refunded RC-20261209-0001: Customer returned unopened item', NULL, 1, '2026-12-09 10:43:00'),
(77, 2, 'Void', 2, 'Refunded RC-20261209-0001: Customer returned unopened item', NULL, 1, '2026-12-09 10:43:00'),
(78, 10, 'Sale', -1, 'Sale RC-20261209-0002', NULL, 1, '2026-12-09 11:23:00'),
(79, 2, 'Sale', -1, 'Sale RC-20261209-0002', NULL, 1, '2026-12-09 11:23:00'),
(80, 9, 'Sale', -1, 'Sale RC-20261209-0003', NULL, 1, '2026-12-09 14:40:00'),
(81, 8, 'Sale', -3, 'Sale RC-20261209-0003', NULL, 1, '2026-12-09 14:40:00'),
(82, 14, 'Sale', -1, 'Sale RC-20261209-0003', NULL, 1, '2026-12-09 14:40:00'),
(83, 12, 'Sale', -3, 'Sale RC-20261209-0004', NULL, 1, '2026-12-09 15:11:00'),
(84, 3, 'Sale', -1, 'Sale RC-20261209-0004', NULL, 1, '2026-12-09 15:11:00'),
(85, 16, 'Sale', -3, 'Sale RC-20261209-0004', NULL, 1, '2026-12-09 15:11:00'),
(86, 3, 'Sale', -1, 'Sale RC-20261210-0001', NULL, 1, '2026-12-10 10:35:00'),
(87, 12, 'Sale', -3, 'Sale RC-20261210-0001', NULL, 1, '2026-12-10 10:35:00'),
(88, 14, 'Sale', -1, 'Sale RC-20261210-0001', NULL, 1, '2026-12-10 10:35:00'),
(89, 8, 'Sale', -3, 'Sale RC-20261210-0002', NULL, 1, '2026-12-10 14:03:00'),
(90, 9, 'Sale', -3, 'Sale RC-20261210-0002', NULL, 1, '2026-12-10 14:03:00'),
(91, 8, 'Sale', -1, 'Sale RC-20261210-0003', NULL, 1, '2026-12-10 14:13:00'),
(92, 10, 'Sale', -1, 'Sale RC-20261210-0003', NULL, 1, '2026-12-10 14:13:00'),
(93, 13, 'Sale', -2, 'Sale RC-20261210-0003', NULL, 1, '2026-12-10 14:13:00'),
(94, 16, 'Sale', -1, 'Sale RC-20261210-0004', NULL, 1, '2026-12-10 15:04:00'),
(95, 9, 'Sale', -2, 'Sale RC-20261211-0001', NULL, 1, '2026-12-11 12:29:00'),
(96, 12, 'Sale', -2, 'Sale RC-20261211-0002', NULL, 1, '2026-12-11 13:43:00'),
(97, 3, 'Sale', -1, 'Sale RC-20261211-0003', NULL, 1, '2026-12-11 14:27:00'),
(98, 4, 'Sale', -1, 'Sale RC-20261211-0003', NULL, 1, '2026-12-11 14:27:00'),
(99, 11, 'Sale', -1, 'Sale RC-20261211-0004', NULL, 1, '2026-12-11 14:59:00'),
(100, 15, 'Adjustment', -1, 'Physical count correction', NULL, 1, '2026-12-11 16:00:00'),
(101, 15, 'Sale', -1, 'Sale R20261213221255763', NULL, 1, '2026-12-13 22:12:47'),
(102, 13, 'Sale', -1, 'Sale R20261213221255763', NULL, 1, '2026-12-13 22:12:47'),
(103, 15, 'StockOut', -1, 'Damaged', NULL, 1, '2026-12-13 22:13:43'),
(104, 15, 'StockIn', 1, NULL, 4, 1, '2026-12-13 22:14:37'),
(105, 15, 'StockIn', 10, NULL, NULL, 1, '2026-12-13 22:16:47'),
(106, 15, 'Sale', -1, 'Sale R20261213221832843', NULL, 1, '2026-12-13 22:18:24'),
(107, 15, 'Void', 1, 'Void: Customer changed mind', NULL, 1, '2026-12-13 22:25:13'),
(108, 15, 'StockIn', 20, 'Purchase order received', 4, 1, '2026-12-13 22:32:49');

-- --------------------------------------------------------

--
-- Table structure for table `suppliers`
--

CREATE TABLE `suppliers` (
  `SupplierId` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `ContactPerson` varchar(100) DEFAULT NULL,
  `Phone` varchar(30) DEFAULT NULL,
  `Email` varchar(100) DEFAULT NULL,
  `Address` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `suppliers`
--

INSERT INTO `suppliers` (`SupplierId`, `Name`, `ContactPerson`, `Phone`, `Email`, `Address`) VALUES
(1, 'Sample Supplier', 'Juan Dela Cruz', '09123456789', 'supplier@example.com', 'Davao City'),
(2, 'Mindanao Food Distributors', 'Maria Santos', '09171234567', 'orders@mindanaofood.example.com', 'Matina, Davao City'),
(3, 'Davao Beverage Trading', 'Pedro Reyes', '09281234567', 'sales@davaobev.example.com', 'Buhangin, Davao City'),
(4, 'Campus School Supplies', 'Analim', '09391234567', 'hello@campussupplies.example.com', 'Toril, Davao City');

-- --------------------------------------------------------

--
-- Table structure for table `transactionitems`
--

CREATE TABLE `transactionitems` (
  `TransactionItemId` int(11) NOT NULL,
  `TransactionId` int(11) NOT NULL,
  `ProductId` int(11) NOT NULL,
  `Quantity` int(11) NOT NULL CHECK (`Quantity` > 0),
  `UnitPrice` decimal(10,2) NOT NULL,
  `CostPrice` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `transactionitems`
--

INSERT INTO `transactionitems` (`TransactionItemId`, `TransactionId`, `ProductId`, `Quantity`, `UnitPrice`, `CostPrice`) VALUES
(1, 1, 12, 1, 25.00, 18.00),
(2, 1, 5, 1, 65.00, 46.00),
(3, 2, 10, 3, 20.00, 10.00),
(4, 3, 15, 3, 12.00, 8.00),
(5, 3, 5, 1, 65.00, 46.00),
(6, 4, 14, 1, 30.00, 20.00),
(7, 4, 3, 1, 15.00, 9.00),
(8, 4, 13, 2, 15.00, 9.00),
(9, 5, 3, 3, 15.00, 9.00),
(10, 6, 12, 2, 25.00, 18.00),
(11, 6, 10, 3, 20.00, 10.00),
(12, 7, 3, 1, 15.00, 9.00),
(13, 8, 3, 1, 15.00, 9.00),
(14, 8, 1, 3, 55.00, 38.00),
(15, 8, 12, 2, 25.00, 18.00),
(16, 9, 13, 1, 15.00, 9.00),
(17, 9, 15, 1, 12.00, 8.00),
(18, 9, 11, 2, 20.00, 15.00),
(19, 10, 4, 2, 60.00, 42.00),
(20, 11, 10, 1, 20.00, 10.00),
(21, 12, 13, 2, 15.00, 9.00),
(22, 12, 15, 1, 12.00, 8.00),
(23, 13, 13, 1, 15.00, 9.00),
(24, 13, 9, 1, 30.00, 19.00),
(25, 14, 9, 1, 30.00, 19.00),
(26, 14, 12, 2, 25.00, 18.00),
(27, 14, 7, 1, 20.00, 15.00),
(28, 15, 6, 1, 35.00, 22.00),
(29, 16, 8, 3, 25.00, 16.00),
(30, 16, 1, 1, 55.00, 38.00),
(31, 16, 16, 1, 45.00, 34.00),
(32, 17, 5, 2, 65.00, 46.00),
(33, 18, 11, 3, 20.00, 15.00),
(34, 18, 3, 3, 15.00, 9.00),
(35, 18, 12, 1, 25.00, 18.00),
(36, 19, 13, 2, 15.00, 9.00),
(37, 19, 7, 1, 20.00, 15.00),
(38, 19, 15, 2, 12.00, 8.00),
(39, 20, 7, 1, 20.00, 15.00),
(40, 21, 6, 1, 35.00, 22.00),
(41, 21, 2, 3, 20.00, 15.00),
(42, 22, 1, 3, 55.00, 38.00),
(43, 23, 4, 1, 60.00, 42.00),
(44, 23, 6, 1, 35.00, 22.00),
(45, 23, 10, 1, 20.00, 10.00),
(46, 24, 9, 1, 30.00, 19.00),
(47, 25, 4, 2, 60.00, 42.00),
(48, 25, 2, 2, 20.00, 15.00),
(49, 26, 10, 1, 20.00, 10.00),
(50, 26, 2, 1, 20.00, 15.00),
(51, 27, 9, 1, 30.00, 19.00),
(52, 27, 8, 3, 25.00, 16.00),
(53, 27, 14, 1, 30.00, 20.00),
(54, 28, 12, 3, 25.00, 18.00),
(55, 28, 3, 1, 15.00, 9.00),
(56, 28, 16, 3, 45.00, 34.00),
(57, 29, 3, 1, 15.00, 9.00),
(58, 29, 12, 3, 25.00, 18.00),
(59, 29, 14, 1, 30.00, 20.00),
(60, 30, 8, 3, 25.00, 16.00),
(61, 30, 9, 3, 30.00, 19.00),
(62, 31, 8, 1, 25.00, 16.00),
(63, 31, 10, 1, 20.00, 10.00),
(64, 31, 13, 2, 15.00, 9.00),
(65, 32, 16, 1, 45.00, 34.00),
(66, 33, 9, 2, 30.00, 19.00),
(67, 34, 12, 2, 25.00, 18.00),
(68, 35, 3, 1, 15.00, 9.00),
(69, 35, 4, 1, 60.00, 42.00),
(70, 36, 11, 1, 20.00, 15.00),
(71, 37, 15, 1, 12.00, 8.00),
(72, 37, 13, 1, 15.00, 9.00),
(73, 38, 15, 1, 12.00, 8.00);

-- --------------------------------------------------------

--
-- Table structure for table `transactions`
--

CREATE TABLE `transactions` (
  `TransactionId` int(11) NOT NULL,
  `ReceiptNo` varchar(30) NOT NULL,
  `CashierId` int(11) NOT NULL,
  `TransactionDate` datetime NOT NULL DEFAULT current_timestamp(),
  `AmountPaid` decimal(10,2) NOT NULL,
  `Status` varchar(20) NOT NULL DEFAULT 'Completed' CHECK (`Status` in ('Completed','Voided','Refunded')),
  `VoidedById` int(11) DEFAULT NULL,
  `VoidReason` varchar(255) DEFAULT NULL,
  `VoidDate` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `transactions`
--

INSERT INTO `transactions` (`TransactionId`, `ReceiptNo`, `CashierId`, `TransactionDate`, `AmountPaid`, `Status`, `VoidedById`, `VoidReason`, `VoidDate`) VALUES
(1, 'RC-20261201-0001', 1, '2026-12-01 10:04:00', 100.00, 'Completed', NULL, NULL, NULL),
(2, 'RC-20261201-0002', 1, '2026-12-01 12:09:00', 100.00, 'Completed', NULL, NULL, NULL),
(3, 'RC-20261201-0003', 1, '2026-12-01 13:41:00', 101.00, 'Completed', NULL, NULL, NULL),
(4, 'RC-20261201-0004', 1, '2026-12-01 14:06:00', 100.00, 'Completed', NULL, NULL, NULL),
(5, 'RC-20261202-0001', 1, '2026-12-02 10:05:00', 50.00, 'Completed', NULL, NULL, NULL),
(6, 'RC-20261202-0002', 1, '2026-12-02 10:58:00', 200.00, 'Completed', NULL, NULL, NULL),
(7, 'RC-20261202-0003', 1, '2026-12-02 12:37:00', 100.00, 'Completed', NULL, NULL, NULL),
(8, 'RC-20261202-0004', 1, '2026-12-02 14:13:00', 250.00, 'Completed', NULL, NULL, NULL),
(9, 'RC-20261203-0001', 1, '2026-12-03 10:15:00', 100.00, 'Completed', NULL, NULL, NULL),
(10, 'RC-20261203-0002', 1, '2026-12-03 10:35:00', 120.00, 'Completed', NULL, NULL, NULL),
(11, 'RC-20261203-0003', 1, '2026-12-03 13:03:00', 20.00, 'Voided', 1, 'Wrong item entered', '2026-12-03 13:09:00'),
(12, 'RC-20261203-0004', 1, '2026-12-03 13:26:00', 60.00, 'Completed', NULL, NULL, NULL),
(13, 'RC-20261204-0001', 1, '2026-12-04 10:36:00', 100.00, 'Completed', NULL, NULL, NULL),
(14, 'RC-20261204-0002', 1, '2026-12-04 11:40:00', 100.00, 'Completed', NULL, NULL, NULL),
(15, 'RC-20261204-0003', 1, '2026-12-04 14:07:00', 40.00, 'Completed', NULL, NULL, NULL),
(16, 'RC-20261204-0004', 1, '2026-12-04 15:37:00', 200.00, 'Completed', NULL, NULL, NULL),
(17, 'RC-20261207-0001', 1, '2026-12-07 10:14:00', 150.00, 'Completed', NULL, NULL, NULL),
(18, 'RC-20261207-0002', 1, '2026-12-07 10:35:00', 200.00, 'Completed', NULL, NULL, NULL),
(19, 'RC-20261207-0003', 1, '2026-12-07 11:18:00', 100.00, 'Completed', NULL, NULL, NULL),
(20, 'RC-20261207-0004', 1, '2026-12-07 14:25:00', 20.00, 'Completed', NULL, NULL, NULL),
(21, 'RC-20261208-0001', 1, '2026-12-08 13:09:00', 95.00, 'Completed', NULL, NULL, NULL),
(22, 'RC-20261208-0002', 1, '2026-12-08 14:07:00', 180.00, 'Completed', NULL, NULL, NULL),
(23, 'RC-20261208-0003', 1, '2026-12-08 14:19:00', 200.00, 'Completed', NULL, NULL, NULL),
(24, 'RC-20261208-0004', 1, '2026-12-08 14:52:00', 50.00, 'Completed', NULL, NULL, NULL),
(25, 'RC-20261209-0001', 1, '2026-12-09 10:37:00', 200.00, 'Refunded', 1, 'Customer returned unopened item', '2026-12-09 10:43:00'),
(26, 'RC-20261209-0002', 1, '2026-12-09 11:23:00', 50.00, 'Completed', NULL, NULL, NULL),
(27, 'RC-20261209-0003', 1, '2026-12-09 14:40:00', 140.00, 'Completed', NULL, NULL, NULL),
(28, 'RC-20261209-0004', 1, '2026-12-09 15:11:00', 250.00, 'Completed', NULL, NULL, NULL),
(29, 'RC-20261210-0001', 1, '2026-12-10 10:35:00', 120.00, 'Completed', NULL, NULL, NULL),
(30, 'RC-20261210-0002', 1, '2026-12-10 14:03:00', 200.00, 'Completed', NULL, NULL, NULL),
(31, 'RC-20261210-0003', 1, '2026-12-10 14:13:00', 80.00, 'Completed', NULL, NULL, NULL),
(32, 'RC-20261210-0004', 1, '2026-12-10 15:04:00', 45.00, 'Completed', NULL, NULL, NULL),
(33, 'RC-20261211-0001', 1, '2026-12-11 12:29:00', 100.00, 'Completed', NULL, NULL, NULL),
(34, 'RC-20261211-0002', 1, '2026-12-11 13:43:00', 50.00, 'Completed', NULL, NULL, NULL),
(35, 'RC-20261211-0003', 1, '2026-12-11 14:27:00', 100.00, 'Completed', NULL, NULL, NULL),
(36, 'RC-20261211-0004', 1, '2026-12-11 14:59:00', 100.00, 'Completed', NULL, NULL, NULL),
(37, 'R20261213221255763', 1, '2026-12-13 22:12:47', 30.00, 'Completed', NULL, NULL, NULL),
(38, 'R20261213221832843', 1, '2026-12-13 22:18:24', 15.00, 'Voided', 1, 'Customer changed mind', '2026-12-13 22:25:13');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `UserId` int(11) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `FullName` varchar(100) NOT NULL,
  `PasswordHash` varchar(200) NOT NULL,
  `RoleId` int(11) NOT NULL,
  `IsActive` tinyint(1) NOT NULL DEFAULT 1,
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`UserId`, `Username`, `FullName`, `PasswordHash`, `RoleId`, `IsActive`, `CreatedAt`) VALUES
(1, 'admin', 'System Administrator', '100000.ExhLMg3fMDEpL2uBo/OZMw==.mvc3Le3AT04BiCwWxvifvTpgSnTvS0BEHZoBFE0foZs=', 1, 1, '2026-12-12 15:39:14'),
(2, 'JohnZenin', 'John Kaisen Zenin', '100000.H6c1q+In7sJs2bhLEMaJFA==.o+/8LYBgEECvF36dLcdw0WB2yzyGXu8nR57U2g9mV24=', 2, 1, '2026-12-13 22:38:52');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `activitylog`
--
ALTER TABLE `activitylog`
  ADD PRIMARY KEY (`LogId`),
  ADD KEY `UserId` (`UserId`);

--
-- Indexes for table `productcategories`
--
ALTER TABLE `productcategories`
  ADD PRIMARY KEY (`CategoryId`),
  ADD UNIQUE KEY `CategoryName` (`CategoryName`);

--
-- Indexes for table `products`
--
ALTER TABLE `products`
  ADD PRIMARY KEY (`ProductId`),
  ADD UNIQUE KEY `ProductCode` (`ProductCode`),
  ADD KEY `CategoryId` (`CategoryId`),
  ADD KEY `IX_Products_Name` (`Name`);

--
-- Indexes for table `purchaseorderitems`
--
ALTER TABLE `purchaseorderitems`
  ADD PRIMARY KEY (`PurchaseOrderItemId`),
  ADD KEY `PurchaseOrderId` (`PurchaseOrderId`),
  ADD KEY `ProductId` (`ProductId`);

--
-- Indexes for table `purchaseorders`
--
ALTER TABLE `purchaseorders`
  ADD PRIMARY KEY (`PurchaseOrderId`),
  ADD UNIQUE KEY `PoNumber` (`PoNumber`),
  ADD KEY `SupplierId` (`SupplierId`),
  ADD KEY `CreatedById` (`CreatedById`),
  ADD KEY `ReceivedById` (`ReceivedById`);

--
-- Indexes for table `roles`
--
ALTER TABLE `roles`
  ADD PRIMARY KEY (`RoleId`),
  ADD UNIQUE KEY `RoleName` (`RoleName`);

--
-- Indexes for table `stockmovements`
--
ALTER TABLE `stockmovements`
  ADD PRIMARY KEY (`StockMovementId`),
  ADD KEY `SupplierId` (`SupplierId`),
  ADD KEY `UserId` (`UserId`),
  ADD KEY `IX_StockMov_Product` (`ProductId`);

--
-- Indexes for table `suppliers`
--
ALTER TABLE `suppliers`
  ADD PRIMARY KEY (`SupplierId`);

--
-- Indexes for table `transactionitems`
--
ALTER TABLE `transactionitems`
  ADD PRIMARY KEY (`TransactionItemId`),
  ADD KEY `ProductId` (`ProductId`),
  ADD KEY `IX_TransItems_Trans` (`TransactionId`);

--
-- Indexes for table `transactions`
--
ALTER TABLE `transactions`
  ADD PRIMARY KEY (`TransactionId`),
  ADD UNIQUE KEY `ReceiptNo` (`ReceiptNo`),
  ADD KEY `CashierId` (`CashierId`),
  ADD KEY `VoidedById` (`VoidedById`),
  ADD KEY `IX_Transactions_Date` (`TransactionDate`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`UserId`),
  ADD UNIQUE KEY `Username` (`Username`),
  ADD KEY `RoleId` (`RoleId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `activitylog`
--
ALTER TABLE `activitylog`
  MODIFY `LogId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=53;

--
-- AUTO_INCREMENT for table `productcategories`
--
ALTER TABLE `productcategories`
  MODIFY `CategoryId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `products`
--
ALTER TABLE `products`
  MODIFY `ProductId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `purchaseorderitems`
--
ALTER TABLE `purchaseorderitems`
  MODIFY `PurchaseOrderItemId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- AUTO_INCREMENT for table `purchaseorders`
--
ALTER TABLE `purchaseorders`
  MODIFY `PurchaseOrderId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `roles`
--
ALTER TABLE `roles`
  MODIFY `RoleId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `stockmovements`
--
ALTER TABLE `stockmovements`
  MODIFY `StockMovementId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=109;

--
-- AUTO_INCREMENT for table `suppliers`
--
ALTER TABLE `suppliers`
  MODIFY `SupplierId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `transactionitems`
--
ALTER TABLE `transactionitems`
  MODIFY `TransactionItemId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=74;

--
-- AUTO_INCREMENT for table `transactions`
--
ALTER TABLE `transactions`
  MODIFY `TransactionId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=39;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `UserId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `activitylog`
--
ALTER TABLE `activitylog`
  ADD CONSTRAINT `activitylog_ibfk_1` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`);

--
-- Constraints for table `products`
--
ALTER TABLE `products`
  ADD CONSTRAINT `products_ibfk_1` FOREIGN KEY (`CategoryId`) REFERENCES `productcategories` (`CategoryId`);

--
-- Constraints for table `purchaseorderitems`
--
ALTER TABLE `purchaseorderitems`
  ADD CONSTRAINT `purchaseorderitems_ibfk_1` FOREIGN KEY (`PurchaseOrderId`) REFERENCES `purchaseorders` (`PurchaseOrderId`),
  ADD CONSTRAINT `purchaseorderitems_ibfk_2` FOREIGN KEY (`ProductId`) REFERENCES `products` (`ProductId`);

--
-- Constraints for table `purchaseorders`
--
ALTER TABLE `purchaseorders`
  ADD CONSTRAINT `purchaseorders_ibfk_1` FOREIGN KEY (`SupplierId`) REFERENCES `suppliers` (`SupplierId`),
  ADD CONSTRAINT `purchaseorders_ibfk_2` FOREIGN KEY (`CreatedById`) REFERENCES `users` (`UserId`),
  ADD CONSTRAINT `purchaseorders_ibfk_3` FOREIGN KEY (`ReceivedById`) REFERENCES `users` (`UserId`);

--
-- Constraints for table `stockmovements`
--
ALTER TABLE `stockmovements`
  ADD CONSTRAINT `stockmovements_ibfk_1` FOREIGN KEY (`ProductId`) REFERENCES `products` (`ProductId`),
  ADD CONSTRAINT `stockmovements_ibfk_2` FOREIGN KEY (`SupplierId`) REFERENCES `suppliers` (`SupplierId`),
  ADD CONSTRAINT `stockmovements_ibfk_3` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`);

--
-- Constraints for table `transactionitems`
--
ALTER TABLE `transactionitems`
  ADD CONSTRAINT `transactionitems_ibfk_1` FOREIGN KEY (`TransactionId`) REFERENCES `transactions` (`TransactionId`),
  ADD CONSTRAINT `transactionitems_ibfk_2` FOREIGN KEY (`ProductId`) REFERENCES `products` (`ProductId`);

--
-- Constraints for table `transactions`
--
ALTER TABLE `transactions`
  ADD CONSTRAINT `transactions_ibfk_1` FOREIGN KEY (`CashierId`) REFERENCES `users` (`UserId`),
  ADD CONSTRAINT `transactions_ibfk_2` FOREIGN KEY (`VoidedById`) REFERENCES `users` (`UserId`);

--
-- Constraints for table `users`
--
ALTER TABLE `users`
  ADD CONSTRAINT `users_ibfk_1` FOREIGN KEY (`RoleId`) REFERENCES `roles` (`RoleId`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
