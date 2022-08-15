/*
 Navicat Premium Data Transfer

 Source Server         : 120
 Source Server Type    : MySQL
 Source Server Version : 50729
 Source Host           : 120.53.251.208:3306
 Source Schema         : dev1

 Target Server Type    : MySQL
 Target Server Version : 50799
 File Encoding         : 65001

 Date: 15/08/2022 12:07:14
*/

SET NAMES utf8;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for Sys_City
-- ----------------------------
CREATE TABLE `Sys_City`  (
  `CityId` int NOT NULL,
  `CityCode` varchar(20) NULL,
  `CityName` varchar(30) NULL,
  `ProvinceCode` varchar(20) NULL,
  PRIMARY KEY (`CityId`)
);

-- ----------------------------
-- Records of Sys_City
-- ----------------------------
INSERT INTO `Sys_City` VALUES (1, '110100', '市辖区', '110000');
INSERT INTO `Sys_City` VALUES (2, '110200', '县', '110000');
INSERT INTO `Sys_City` VALUES (3, '120100', '市辖区', '120000');
INSERT INTO `Sys_City` VALUES (4, '120200', '县', '120000');
INSERT INTO `Sys_City` VALUES (5, '130100', '石家庄市', '130000');
INSERT INTO `Sys_City` VALUES (6, '130200', '唐山市', '130000');
INSERT INTO `Sys_City` VALUES (7, '130300', '秦皇岛市', '130000');
INSERT INTO `Sys_City` VALUES (8, '130400', '邯郸市', '130000');
INSERT INTO `Sys_City` VALUES (9, '130500', '邢台市', '130000');
INSERT INTO `Sys_City` VALUES (10, '130600', '保定市', '130000');
INSERT INTO `Sys_City` VALUES (11, '130700', '张家口市', '130000');
INSERT INTO `Sys_City` VALUES (12, '130800', '承德市', '130000');
INSERT INTO `Sys_City` VALUES (13, '130900', '沧州市', '130000');
INSERT INTO `Sys_City` VALUES (14, '131000', '廊坊市', '130000');
INSERT INTO `Sys_City` VALUES (15, '131100', '衡水市', '130000');
INSERT INTO `Sys_City` VALUES (16, '140100', '太原市', '140000');
INSERT INTO `Sys_City` VALUES (17, '140200', '大同市', '140000');
INSERT INTO `Sys_City` VALUES (18, '140300', '阳泉市', '140000');
INSERT INTO `Sys_City` VALUES (19, '140400', '长治市', '140000');
INSERT INTO `Sys_City` VALUES (20, '140500', '晋城市', '140000');
INSERT INTO `Sys_City` VALUES (21, '140600', '朔州市', '140000');
INSERT INTO `Sys_City` VALUES (22, '140700', '晋中市', '140000');
INSERT INTO `Sys_City` VALUES (23, '140800', '运城市', '140000');
INSERT INTO `Sys_City` VALUES (24, '140900', '忻州市', '140000');
INSERT INTO `Sys_City` VALUES (25, '141000', '临汾市', '140000');
INSERT INTO `Sys_City` VALUES (26, '141100', '吕梁市', '140000');
INSERT INTO `Sys_City` VALUES (27, '150100', '呼和浩特市', '150000');
INSERT INTO `Sys_City` VALUES (28, '150200', '包头市', '150000');
INSERT INTO `Sys_City` VALUES (29, '150300', '乌海市', '150000');
INSERT INTO `Sys_City` VALUES (30, '150400', '赤峰市', '150000');
INSERT INTO `Sys_City` VALUES (31, '150500', '通辽市', '150000');
INSERT INTO `Sys_City` VALUES (32, '150600', '鄂尔多斯市', '150000');
INSERT INTO `Sys_City` VALUES (33, '150700', '呼伦贝尔市', '150000');
INSERT INTO `Sys_City` VALUES (34, '150800', '巴彦淖尔市', '150000');
INSERT INTO `Sys_City` VALUES (35, '150900', '乌兰察布市', '150000');
INSERT INTO `Sys_City` VALUES (36, '152200', '兴安盟', '150000');
INSERT INTO `Sys_City` VALUES (37, '152500', '锡林郭勒盟', '150000');
INSERT INTO `Sys_City` VALUES (38, '152900', '阿拉善盟', '150000');
INSERT INTO `Sys_City` VALUES (39, '210100', '沈阳市', '210000');
INSERT INTO `Sys_City` VALUES (40, '210200', '大连市', '210000');
INSERT INTO `Sys_City` VALUES (41, '210300', '鞍山市', '210000');
INSERT INTO `Sys_City` VALUES (42, '210400', '抚顺市', '210000');
INSERT INTO `Sys_City` VALUES (43, '210500', '本溪市', '210000');
INSERT INTO `Sys_City` VALUES (44, '210600', '丹东市', '210000');
INSERT INTO `Sys_City` VALUES (45, '210700', '锦州市', '210000');
INSERT INTO `Sys_City` VALUES (46, '210800', '营口市', '210000');
INSERT INTO `Sys_City` VALUES (47, '210900', '阜新市', '210000');
INSERT INTO `Sys_City` VALUES (48, '211000', '辽阳市', '210000');
INSERT INTO `Sys_City` VALUES (49, '211100', '盘锦市', '210000');
INSERT INTO `Sys_City` VALUES (50, '211200', '铁岭市', '210000');
INSERT INTO `Sys_City` VALUES (51, '211300', '朝阳市', '210000');
INSERT INTO `Sys_City` VALUES (52, '211400', '葫芦岛市', '210000');
INSERT INTO `Sys_City` VALUES (53, '220100', '长春市', '220000');
INSERT INTO `Sys_City` VALUES (54, '220200', '吉林市', '220000');
INSERT INTO `Sys_City` VALUES (55, '220300', '四平市', '220000');
INSERT INTO `Sys_City` VALUES (56, '220400', '辽源市', '220000');
INSERT INTO `Sys_City` VALUES (57, '220500', '通化市', '220000');
INSERT INTO `Sys_City` VALUES (58, '220600', '白山市', '220000');
INSERT INTO `Sys_City` VALUES (59, '220700', '松原市', '220000');
INSERT INTO `Sys_City` VALUES (60, '220800', '白城市', '220000');
INSERT INTO `Sys_City` VALUES (61, '222400', '延边朝鲜族自治州', '220000');
INSERT INTO `Sys_City` VALUES (62, '230100', '哈尔滨市', '230000');
INSERT INTO `Sys_City` VALUES (63, '230200', '齐齐哈尔市', '230000');
INSERT INTO `Sys_City` VALUES (64, '230300', '鸡西市', '230000');
INSERT INTO `Sys_City` VALUES (65, '230400', '鹤岗市', '230000');
INSERT INTO `Sys_City` VALUES (66, '230500', '双鸭山市', '230000');
INSERT INTO `Sys_City` VALUES (67, '230600', '大庆市', '230000');
INSERT INTO `Sys_City` VALUES (68, '230700', '伊春市', '230000');
INSERT INTO `Sys_City` VALUES (69, '230800', '佳木斯市', '230000');
INSERT INTO `Sys_City` VALUES (70, '230900', '七台河市', '230000');
INSERT INTO `Sys_City` VALUES (71, '231000', '牡丹江市', '230000');
INSERT INTO `Sys_City` VALUES (72, '231100', '黑河市', '230000');
INSERT INTO `Sys_City` VALUES (73, '231200', '绥化市', '230000');
INSERT INTO `Sys_City` VALUES (74, '232700', '大兴安岭地区', '230000');
INSERT INTO `Sys_City` VALUES (75, '310100', '市辖区', '310000');
INSERT INTO `Sys_City` VALUES (76, '310200', '县', '310000');
INSERT INTO `Sys_City` VALUES (77, '320100', '南京市', '320000');
INSERT INTO `Sys_City` VALUES (78, '320200', '无锡市', '320000');
INSERT INTO `Sys_City` VALUES (79, '320300', '徐州市', '320000');
INSERT INTO `Sys_City` VALUES (80, '320400', '常州市', '320000');
INSERT INTO `Sys_City` VALUES (81, '320500', '苏州市', '320000');
INSERT INTO `Sys_City` VALUES (82, '320600', '南通市', '320000');
INSERT INTO `Sys_City` VALUES (83, '320700', '连云港市', '320000');
INSERT INTO `Sys_City` VALUES (84, '320800', '淮安市', '320000');
INSERT INTO `Sys_City` VALUES (85, '320900', '盐城市', '320000');
INSERT INTO `Sys_City` VALUES (86, '321000', '扬州市', '320000');
INSERT INTO `Sys_City` VALUES (87, '321100', '镇江市', '320000');
INSERT INTO `Sys_City` VALUES (88, '321200', '泰州市', '320000');
INSERT INTO `Sys_City` VALUES (89, '321300', '宿迁市', '320000');
INSERT INTO `Sys_City` VALUES (90, '330100', '杭州市', '330000');
INSERT INTO `Sys_City` VALUES (91, '330200', '宁波市', '330000');
INSERT INTO `Sys_City` VALUES (92, '330300', '温州市', '330000');
INSERT INTO `Sys_City` VALUES (93, '330400', '嘉兴市', '330000');
INSERT INTO `Sys_City` VALUES (94, '330500', '湖州市', '330000');
INSERT INTO `Sys_City` VALUES (95, '330600', '绍兴市', '330000');
INSERT INTO `Sys_City` VALUES (96, '330700', '金华市', '330000');
INSERT INTO `Sys_City` VALUES (97, '330800', '衢州市', '330000');
INSERT INTO `Sys_City` VALUES (98, '330900', '舟山市', '330000');
INSERT INTO `Sys_City` VALUES (99, '331000', '台州市', '330000');
INSERT INTO `Sys_City` VALUES (100, '331100', '丽水市', '330000');
INSERT INTO `Sys_City` VALUES (101, '340100', '合肥市', '340000');
INSERT INTO `Sys_City` VALUES (102, '340200', '芜湖市', '340000');
INSERT INTO `Sys_City` VALUES (103, '340300', '蚌埠市', '340000');
INSERT INTO `Sys_City` VALUES (104, '340400', '淮南市', '340000');
INSERT INTO `Sys_City` VALUES (105, '340500', '马鞍山市', '340000');
INSERT INTO `Sys_City` VALUES (106, '340600', '淮北市', '340000');
INSERT INTO `Sys_City` VALUES (107, '340700', '铜陵市', '340000');
INSERT INTO `Sys_City` VALUES (108, '340800', '安庆市', '340000');
INSERT INTO `Sys_City` VALUES (109, '341000', '黄山市', '340000');
INSERT INTO `Sys_City` VALUES (110, '341100', '滁州市', '340000');
INSERT INTO `Sys_City` VALUES (111, '341200', '阜阳市', '340000');
INSERT INTO `Sys_City` VALUES (112, '341300', '宿州市', '340000');
INSERT INTO `Sys_City` VALUES (113, '341400', '巢湖市', '340000');
INSERT INTO `Sys_City` VALUES (114, '341500', '六安市', '340000');
INSERT INTO `Sys_City` VALUES (115, '341600', '亳州市', '340000');
INSERT INTO `Sys_City` VALUES (116, '341700', '池州市', '340000');
INSERT INTO `Sys_City` VALUES (117, '341800', '宣城市', '340000');
INSERT INTO `Sys_City` VALUES (118, '350100', '福州市', '350000');
INSERT INTO `Sys_City` VALUES (119, '350200', '厦门市', '350000');
INSERT INTO `Sys_City` VALUES (120, '350300', '莆田市', '350000');
INSERT INTO `Sys_City` VALUES (121, '350400', '三明市', '350000');
INSERT INTO `Sys_City` VALUES (122, '350500', '泉州市', '350000');
INSERT INTO `Sys_City` VALUES (123, '350600', '漳州市', '350000');
INSERT INTO `Sys_City` VALUES (124, '350700', '南平市', '350000');
INSERT INTO `Sys_City` VALUES (125, '350800', '龙岩市', '350000');
INSERT INTO `Sys_City` VALUES (126, '350900', '宁德市', '350000');
INSERT INTO `Sys_City` VALUES (127, '360100', '南昌市', '360000');
INSERT INTO `Sys_City` VALUES (128, '360200', '景德镇市', '360000');
INSERT INTO `Sys_City` VALUES (129, '360300', '萍乡市', '360000');
INSERT INTO `Sys_City` VALUES (130, '360400', '九江市', '360000');
INSERT INTO `Sys_City` VALUES (131, '360500', '新余市', '360000');
INSERT INTO `Sys_City` VALUES (132, '360600', '鹰潭市', '360000');
INSERT INTO `Sys_City` VALUES (133, '360700', '赣州市', '360000');
INSERT INTO `Sys_City` VALUES (134, '360800', '吉安市', '360000');
INSERT INTO `Sys_City` VALUES (135, '360900', '宜春市', '360000');
INSERT INTO `Sys_City` VALUES (136, '361000', '抚州市', '360000');
INSERT INTO `Sys_City` VALUES (137, '361100', '上饶市', '360000');
INSERT INTO `Sys_City` VALUES (138, '370100', '济南市', '370000');
INSERT INTO `Sys_City` VALUES (139, '370200', '青岛市', '370000');
INSERT INTO `Sys_City` VALUES (140, '370300', '淄博市', '370000');
INSERT INTO `Sys_City` VALUES (141, '370400', '枣庄市', '370000');
INSERT INTO `Sys_City` VALUES (142, '370500', '东营市', '370000');
INSERT INTO `Sys_City` VALUES (143, '370600', '烟台市', '370000');
INSERT INTO `Sys_City` VALUES (144, '370700', '潍坊市', '370000');
INSERT INTO `Sys_City` VALUES (145, '370800', '济宁市', '370000');
INSERT INTO `Sys_City` VALUES (146, '370900', '泰安市', '370000');
INSERT INTO `Sys_City` VALUES (147, '371000', '威海市', '370000');
INSERT INTO `Sys_City` VALUES (148, '371100', '日照市', '370000');
INSERT INTO `Sys_City` VALUES (149, '371200', '莱芜市', '370000');
INSERT INTO `Sys_City` VALUES (150, '371300', '临沂市', '370000');
INSERT INTO `Sys_City` VALUES (151, '371400', '德州市', '370000');
INSERT INTO `Sys_City` VALUES (152, '371500', '聊城市', '370000');
INSERT INTO `Sys_City` VALUES (153, '371600', '滨州市', '370000');
INSERT INTO `Sys_City` VALUES (154, '371700', '荷泽市', '370000');
INSERT INTO `Sys_City` VALUES (155, '410100', '郑州市', '410000');
INSERT INTO `Sys_City` VALUES (156, '410200', '开封市', '410000');
INSERT INTO `Sys_City` VALUES (157, '410300', '洛阳市', '410000');
INSERT INTO `Sys_City` VALUES (158, '410400', '平顶山市', '410000');
INSERT INTO `Sys_City` VALUES (159, '410500', '安阳市', '410000');
INSERT INTO `Sys_City` VALUES (160, '410600', '鹤壁市', '410000');
INSERT INTO `Sys_City` VALUES (161, '410700', '新乡市', '410000');
INSERT INTO `Sys_City` VALUES (162, '410800', '焦作市', '410000');
INSERT INTO `Sys_City` VALUES (163, '410900', '濮阳市', '410000');
INSERT INTO `Sys_City` VALUES (164, '411000', '许昌市', '410000');
INSERT INTO `Sys_City` VALUES (165, '411100', '漯河市', '410000');
INSERT INTO `Sys_City` VALUES (166, '411200', '三门峡市', '410000');
INSERT INTO `Sys_City` VALUES (167, '411300', '南阳市', '410000');
INSERT INTO `Sys_City` VALUES (168, '411400', '商丘市', '410000');
INSERT INTO `Sys_City` VALUES (169, '411500', '信阳市', '410000');
INSERT INTO `Sys_City` VALUES (170, '411600', '周口市', '410000');
INSERT INTO `Sys_City` VALUES (171, '411700', '驻马店市', '410000');
INSERT INTO `Sys_City` VALUES (172, '420100', '武汉市', '420000');
INSERT INTO `Sys_City` VALUES (173, '420200', '黄石市', '420000');
INSERT INTO `Sys_City` VALUES (174, '420300', '十堰市', '420000');
INSERT INTO `Sys_City` VALUES (175, '420500', '宜昌市', '420000');
INSERT INTO `Sys_City` VALUES (176, '420600', '襄樊市', '420000');
INSERT INTO `Sys_City` VALUES (177, '420700', '鄂州市', '420000');
INSERT INTO `Sys_City` VALUES (178, '420800', '荆门市', '420000');
INSERT INTO `Sys_City` VALUES (179, '420900', '孝感市', '420000');
INSERT INTO `Sys_City` VALUES (180, '421000', '荆州市', '420000');
INSERT INTO `Sys_City` VALUES (181, '421100', '黄冈市', '420000');
INSERT INTO `Sys_City` VALUES (182, '421200', '咸宁市', '420000');
INSERT INTO `Sys_City` VALUES (183, '421300', '随州市', '420000');
INSERT INTO `Sys_City` VALUES (184, '422800', '恩施土家族苗族自治州', '420000');
INSERT INTO `Sys_City` VALUES (185, '429000', '省直辖行政单位', '420000');
INSERT INTO `Sys_City` VALUES (186, '430100', '长沙市', '430000');
INSERT INTO `Sys_City` VALUES (187, '430200', '株洲市', '430000');
INSERT INTO `Sys_City` VALUES (188, '430300', '湘潭市', '430000');
INSERT INTO `Sys_City` VALUES (189, '430400', '衡阳市', '430000');
INSERT INTO `Sys_City` VALUES (190, '430500', '邵阳市', '430000');
INSERT INTO `Sys_City` VALUES (191, '430600', '岳阳市', '430000');
INSERT INTO `Sys_City` VALUES (192, '430700', '常德市', '430000');
INSERT INTO `Sys_City` VALUES (193, '430800', '张家界市', '430000');
INSERT INTO `Sys_City` VALUES (194, '430900', '益阳市', '430000');
INSERT INTO `Sys_City` VALUES (195, '431000', '郴州市', '430000');
INSERT INTO `Sys_City` VALUES (196, '431100', '永州市', '430000');
INSERT INTO `Sys_City` VALUES (197, '431200', '怀化市', '430000');
INSERT INTO `Sys_City` VALUES (198, '431300', '娄底市', '430000');
INSERT INTO `Sys_City` VALUES (199, '433100', '湘西土家族苗族自治州', '430000');
INSERT INTO `Sys_City` VALUES (200, '440100', '广州市', '440000');
INSERT INTO `Sys_City` VALUES (201, '440200', '韶关市', '440000');
INSERT INTO `Sys_City` VALUES (202, '440300', '深圳市', '440000');
INSERT INTO `Sys_City` VALUES (203, '440400', '珠海市', '440000');
INSERT INTO `Sys_City` VALUES (204, '440500', '汕头市', '440000');
INSERT INTO `Sys_City` VALUES (205, '440600', '佛山市', '440000');
INSERT INTO `Sys_City` VALUES (206, '440700', '江门市', '440000');
INSERT INTO `Sys_City` VALUES (207, '440800', '湛江市', '440000');
INSERT INTO `Sys_City` VALUES (208, '440900', '茂名市', '440000');
INSERT INTO `Sys_City` VALUES (209, '441200', '肇庆市', '440000');
INSERT INTO `Sys_City` VALUES (210, '441300', '惠州市', '440000');
INSERT INTO `Sys_City` VALUES (211, '441400', '梅州市', '440000');
INSERT INTO `Sys_City` VALUES (212, '441500', '汕尾市', '440000');
INSERT INTO `Sys_City` VALUES (213, '441600', '河源市', '440000');
INSERT INTO `Sys_City` VALUES (214, '441700', '阳江市', '440000');
INSERT INTO `Sys_City` VALUES (215, '441800', '清远市', '440000');
INSERT INTO `Sys_City` VALUES (216, '441900', '东莞市', '440000');
INSERT INTO `Sys_City` VALUES (217, '442000', '中山市', '440000');
INSERT INTO `Sys_City` VALUES (218, '445100', '潮州市', '440000');
INSERT INTO `Sys_City` VALUES (219, '445200', '揭阳市', '440000');
INSERT INTO `Sys_City` VALUES (220, '445300', '云浮市', '440000');
INSERT INTO `Sys_City` VALUES (221, '450100', '南宁市', '450000');
INSERT INTO `Sys_City` VALUES (222, '450200', '柳州市', '450000');
INSERT INTO `Sys_City` VALUES (223, '450300', '桂林市', '450000');
INSERT INTO `Sys_City` VALUES (224, '450400', '梧州市', '450000');
INSERT INTO `Sys_City` VALUES (225, '450500', '北海市', '450000');
INSERT INTO `Sys_City` VALUES (226, '450600', '防城港市', '450000');
INSERT INTO `Sys_City` VALUES (227, '450700', '钦州市', '450000');
INSERT INTO `Sys_City` VALUES (228, '450800', '贵港市', '450000');
INSERT INTO `Sys_City` VALUES (229, '450900', '玉林市', '450000');
INSERT INTO `Sys_City` VALUES (230, '451000', '百色市', '450000');
INSERT INTO `Sys_City` VALUES (231, '451100', '贺州市', '450000');
INSERT INTO `Sys_City` VALUES (232, '451200', '河池市', '450000');
INSERT INTO `Sys_City` VALUES (233, '451300', '来宾市', '450000');
INSERT INTO `Sys_City` VALUES (234, '451400', '崇左市', '450000');
INSERT INTO `Sys_City` VALUES (235, '460100', '海口市', '460000');
INSERT INTO `Sys_City` VALUES (236, '460200', '三亚市', '460000');
INSERT INTO `Sys_City` VALUES (237, '469000', '省直辖县级行政单位', '460000');
INSERT INTO `Sys_City` VALUES (238, '500100', '市辖区', '500000');
INSERT INTO `Sys_City` VALUES (239, '500200', '县', '500000');
INSERT INTO `Sys_City` VALUES (240, '500300', '市', '500000');
INSERT INTO `Sys_City` VALUES (241, '510100', '成都市', '510000');
INSERT INTO `Sys_City` VALUES (242, '510300', '自贡市', '510000');
INSERT INTO `Sys_City` VALUES (243, '510400', '攀枝花市', '510000');
INSERT INTO `Sys_City` VALUES (244, '510500', '泸州市', '510000');
INSERT INTO `Sys_City` VALUES (245, '510600', '德阳市', '510000');
INSERT INTO `Sys_City` VALUES (246, '510700', '绵阳市', '510000');
INSERT INTO `Sys_City` VALUES (247, '510800', '广元市', '510000');
INSERT INTO `Sys_City` VALUES (248, '510900', '遂宁市', '510000');
INSERT INTO `Sys_City` VALUES (249, '511000', '内江市', '510000');
INSERT INTO `Sys_City` VALUES (250, '511100', '乐山市', '510000');
INSERT INTO `Sys_City` VALUES (251, '511300', '南充市', '510000');
INSERT INTO `Sys_City` VALUES (252, '511400', '眉山市', '510000');
INSERT INTO `Sys_City` VALUES (253, '511500', '宜宾市', '510000');
INSERT INTO `Sys_City` VALUES (254, '511600', '广安市', '510000');
INSERT INTO `Sys_City` VALUES (255, '511700', '达州市', '510000');
INSERT INTO `Sys_City` VALUES (256, '511800', '雅安市', '510000');
INSERT INTO `Sys_City` VALUES (257, '511900', '巴中市', '510000');
INSERT INTO `Sys_City` VALUES (258, '512000', '资阳市', '510000');
INSERT INTO `Sys_City` VALUES (259, '513200', '阿坝藏族羌族自治州', '510000');
INSERT INTO `Sys_City` VALUES (260, '513300', '甘孜藏族自治州', '510000');
INSERT INTO `Sys_City` VALUES (261, '513400', '凉山彝族自治州', '510000');
INSERT INTO `Sys_City` VALUES (262, '520100', '贵阳市', '520000');
INSERT INTO `Sys_City` VALUES (263, '520200', '六盘水市', '520000');
INSERT INTO `Sys_City` VALUES (264, '520300', '遵义市', '520000');
INSERT INTO `Sys_City` VALUES (265, '520400', '安顺市', '520000');
INSERT INTO `Sys_City` VALUES (266, '522200', '铜仁地区', '520000');
INSERT INTO `Sys_City` VALUES (267, '522300', '黔西南布依族苗族自治州', '520000');
INSERT INTO `Sys_City` VALUES (268, '522400', '毕节地区', '520000');
INSERT INTO `Sys_City` VALUES (269, '522600', '黔东南苗族侗族自治州', '520000');
INSERT INTO `Sys_City` VALUES (270, '522700', '黔南布依族苗族自治州', '520000');
INSERT INTO `Sys_City` VALUES (271, '530100', '昆明市', '530000');
INSERT INTO `Sys_City` VALUES (272, '530300', '曲靖市', '530000');
INSERT INTO `Sys_City` VALUES (273, '530400', '玉溪市', '530000');
INSERT INTO `Sys_City` VALUES (274, '530500', '保山市', '530000');
INSERT INTO `Sys_City` VALUES (275, '530600', '昭通市', '530000');
INSERT INTO `Sys_City` VALUES (276, '530700', '丽江市', '530000');
INSERT INTO `Sys_City` VALUES (277, '530800', '思茅市', '530000');
INSERT INTO `Sys_City` VALUES (278, '530900', '临沧市', '530000');
INSERT INTO `Sys_City` VALUES (279, '532300', '楚雄彝族自治州', '530000');
INSERT INTO `Sys_City` VALUES (280, '532500', '红河哈尼族彝族自治州', '530000');
INSERT INTO `Sys_City` VALUES (281, '532600', '文山壮族苗族自治州', '530000');
INSERT INTO `Sys_City` VALUES (282, '532800', '西双版纳傣族自治州', '530000');
INSERT INTO `Sys_City` VALUES (283, '532900', '大理白族自治州', '530000');
INSERT INTO `Sys_City` VALUES (284, '533100', '德宏傣族景颇族自治州', '530000');
INSERT INTO `Sys_City` VALUES (285, '533300', '怒江傈僳族自治州', '530000');
INSERT INTO `Sys_City` VALUES (286, '533400', '迪庆藏族自治州', '530000');
INSERT INTO `Sys_City` VALUES (287, '540100', '拉萨市', '540000');
INSERT INTO `Sys_City` VALUES (288, '542100', '昌都地区', '540000');
INSERT INTO `Sys_City` VALUES (289, '542200', '山南地区', '540000');
INSERT INTO `Sys_City` VALUES (290, '542300', '日喀则地区', '540000');
INSERT INTO `Sys_City` VALUES (291, '542400', '那曲地区', '540000');
INSERT INTO `Sys_City` VALUES (292, '542500', '阿里地区', '540000');
INSERT INTO `Sys_City` VALUES (293, '542600', '林芝地区', '540000');
INSERT INTO `Sys_City` VALUES (294, '610100', '西安市', '610000');
INSERT INTO `Sys_City` VALUES (295, '610200', '铜川市', '610000');
INSERT INTO `Sys_City` VALUES (296, '610300', '宝鸡市', '610000');
INSERT INTO `Sys_City` VALUES (297, '610400', '咸阳市', '610000');
INSERT INTO `Sys_City` VALUES (298, '610500', '渭南市', '610000');
INSERT INTO `Sys_City` VALUES (299, '610600', '延安市', '610000');
INSERT INTO `Sys_City` VALUES (300, '610700', '汉中市', '610000');
INSERT INTO `Sys_City` VALUES (301, '610800', '榆林市', '610000');
INSERT INTO `Sys_City` VALUES (302, '610900', '安康市', '610000');
INSERT INTO `Sys_City` VALUES (303, '611000', '商洛市', '610000');
INSERT INTO `Sys_City` VALUES (304, '620100', '兰州市', '620000');
INSERT INTO `Sys_City` VALUES (305, '620200', '嘉峪关市', '620000');
INSERT INTO `Sys_City` VALUES (306, '620300', '金昌市', '620000');
INSERT INTO `Sys_City` VALUES (307, '620400', '白银市', '620000');
INSERT INTO `Sys_City` VALUES (308, '620500', '天水市', '620000');
INSERT INTO `Sys_City` VALUES (309, '620600', '武威市', '620000');
INSERT INTO `Sys_City` VALUES (310, '620700', '张掖市', '620000');
INSERT INTO `Sys_City` VALUES (311, '620800', '平凉市', '620000');
INSERT INTO `Sys_City` VALUES (312, '620900', '酒泉市', '620000');
INSERT INTO `Sys_City` VALUES (313, '621000', '庆阳市', '620000');
INSERT INTO `Sys_City` VALUES (314, '621100', '定西市', '620000');
INSERT INTO `Sys_City` VALUES (315, '621200', '陇南市', '620000');
INSERT INTO `Sys_City` VALUES (316, '622900', '临夏回族自治州', '620000');
INSERT INTO `Sys_City` VALUES (317, '623000', '甘南藏族自治州', '620000');
INSERT INTO `Sys_City` VALUES (318, '630100', '西宁市', '630000');
INSERT INTO `Sys_City` VALUES (319, '632100', '海东地区', '630000');
INSERT INTO `Sys_City` VALUES (320, '632200', '海北藏族自治州', '630000');
INSERT INTO `Sys_City` VALUES (321, '632300', '黄南藏族自治州', '630000');
INSERT INTO `Sys_City` VALUES (322, '632500', '海南藏族自治州', '630000');
INSERT INTO `Sys_City` VALUES (323, '632600', '果洛藏族自治州', '630000');
INSERT INTO `Sys_City` VALUES (324, '632700', '玉树藏族自治州', '630000');
INSERT INTO `Sys_City` VALUES (325, '632800', '海西蒙古族藏族自治州', '630000');
INSERT INTO `Sys_City` VALUES (326, '640100', '银川市', '640000');
INSERT INTO `Sys_City` VALUES (327, '640200', '石嘴山市', '640000');
INSERT INTO `Sys_City` VALUES (328, '640300', '吴忠市', '640000');
INSERT INTO `Sys_City` VALUES (329, '640400', '固原市', '640000');
INSERT INTO `Sys_City` VALUES (330, '640500', '中卫市', '640000');
INSERT INTO `Sys_City` VALUES (331, '650100', '乌鲁木齐市', '650000');
INSERT INTO `Sys_City` VALUES (332, '650200', '克拉玛依市', '650000');
INSERT INTO `Sys_City` VALUES (333, '652100', '吐鲁番地区', '650000');
INSERT INTO `Sys_City` VALUES (334, '652200', '哈密地区', '650000');
INSERT INTO `Sys_City` VALUES (335, '652300', '昌吉回族自治州', '650000');
INSERT INTO `Sys_City` VALUES (336, '652700', '博尔塔拉蒙古自治州', '650000');
INSERT INTO `Sys_City` VALUES (337, '652800', '巴音郭楞蒙古自治州', '650000');
INSERT INTO `Sys_City` VALUES (338, '652900', '阿克苏地区', '650000');
INSERT INTO `Sys_City` VALUES (339, '653000', '克孜勒苏柯尔克孜自治州', '650000');
INSERT INTO `Sys_City` VALUES (340, '653100', '喀什地区', '650000');
INSERT INTO `Sys_City` VALUES (341, '653200', '和田地区', '650000');
INSERT INTO `Sys_City` VALUES (342, '654000', '伊犁哈萨克自治州', '650000');
INSERT INTO `Sys_City` VALUES (343, '654200', '塔城地区', '650000');
INSERT INTO `Sys_City` VALUES (344, '654300', '阿勒泰地区', '650000');
INSERT INTO `Sys_City` VALUES (345, '659000', '省直辖行政单位', '650000');

-- ----------------------------
-- Table structure for Sys_Dictionary
-- ----------------------------
CREATE TABLE `Sys_Dictionary`  (
  `Dic_ID` int NOT NULL,
  `Config` text NULL,
  `CreateDate` datetime NULL,
  `CreateID` int NULL,
  `Creator` varchar(30) NULL,
  `DBServer` text NULL,
  `DbSql` text NULL,
  `DicName` varchar(100) NOT NULL,
  `DicNo` varchar(100) NOT NULL,
  `Enable` tinyint NOT NULL,
  `Modifier` varchar(30) NULL,
  `ModifyDate` datetime NULL,
  `ModifyID` int NULL,
  `OrderNo` int NULL,
  `ParentId` int NOT NULL,
  `Remark` text NULL,
  PRIMARY KEY (`Dic_ID`)
);

-- ----------------------------
-- Records of Sys_Dictionary
-- ----------------------------
INSERT INTO `Sys_Dictionary` VALUES (3, '{valueField: \'Enable\',\r\ntextField: \'Enable\',\r\n containField: null,\r\n  handler: null }', '2019-07-05 17:36:23.000', NULL, 'admin', '1', NULL, '是否值', 'enable', 1, '超级管理员', '2020-01-05 18:58:01.300', 1, NULL, 0, NULL);
INSERT INTO `Sys_Dictionary` VALUES (30, '{valueField: \'Success\',\r\n textField: \'Success\', \r\n containField: null,\r\n handler: null }\r\n', '2018-06-11 18:26:05.000', 0, '测试超级管理员', NULL, NULL, '响应状态', 'restatus', 1, '测试超级管理员', '2018-06-12 10:21:48.000', 1, NULL, 0, NULL);
INSERT INTO `Sys_Dictionary` VALUES (31, '{valueField: \'LogType\',\r\n textField: \'LogType\', \r\n containField: null,\r\n handler: null }\r\n', '2018-06-12 14:46:07.000', NULL, '测试超级管理员', NULL, NULL, '日志类型', 'log', 1, '测试超级管理员', '2018-08-01 14:41:48.000', 1, NULL, 0, NULL);
INSERT INTO `Sys_Dictionary` VALUES (32, '{valueField: \'Role_Id\',\r\n textField: \'RoleName\', \r\n containField: [\'Role_Id\',\'RoleName\'],\r\n handler: null }\r\n', '2018-06-14 16:48:35.000', NULL, '测试超级管理员', NULL, 'SELECT Role_Id as \'key\',RoleName as \'value\' FROM Sys_Role WHERE Enable=1\r\n', '角色列表', 'roles', 1, '测试超级管理员', '2018-07-13 15:03:53.000', 1, 123, 0, 'sql语句需要key,value列，界面才能绑定数据源');
INSERT INTO `Sys_Dictionary` VALUES (35, '{\r\n valueField: \'AuditStatus\',\r\n textField: \'AuditStatus\',\r\n  containField:null \r\n}', '2018-07-10 10:51:37.000', NULL, '测试超级管理员', NULL, NULL, '审核状态', 'audit', 1, '测试超级管理员', '2018-07-10 11:02:59.000', 1, NULL, 0, NULL);
INSERT INTO `Sys_Dictionary` VALUES (38, '{\r\n valueField: \'City\',\r\n textField: \'City\',\r\n  containField:null \r\n}', '2018-07-10 14:18:25.000', NULL, '测试超级管理员', NULL, '\r\nSELECT  CASE WHEN  CityName=\'市辖区\' THEN  ProvinceName ELSE CityName end  as  \'key\',CASE WHEN  CityName=\'市辖区\' THEN  ProvinceName ELSE CityName end  as  \'value\'  FROM Sys_City AS a \r\nINNER JOIN Sys_Province AS b \r\nON a.ProvinceCode=b.ProvinceCode\r\nWHERE a.CityName<> \'县\'', '城市', 'city', 1, '超级管理员', '2020-02-01 22:27:08.157', 1, NULL, 0, NULL);
INSERT INTO `Sys_Dictionary` VALUES (46, '{\r\n valueField: \'ProvinceName\',\r\n textField: \'ProvinceName\',\r\n  containField:null \r\n}', '2018-07-16 13:27:34.000', NULL, '测试超级管理员', NULL, '\r\nSELECT  CASE WHEN  CityName=\'市辖区\' THEN  ProvinceName ELSE CityName end  as  \'key\',CASE WHEN  CityName=\'市辖区\' THEN  ProvinceName ELSE CityName end  as  \'value\'  FROM Sys_City AS a \r\nINNER JOIN Sys_Province AS b \r\nON a.ProvinceCode=b.ProvinceCode\r\nWHERE a.CityName<> \'县\'', '省列表', 'pro', 1, '超级管理员', '2020-02-01 22:26:59.223', 1, NULL, 0, 'sql语句需要key,value列，界面才能绑定数据源');
INSERT INTO `Sys_Dictionary` VALUES (49, '{\r\n valueField: \'Gender\',\r\n textField: \'Gender\',\r\n  containField:null \r\n}', '2018-07-23 10:04:45.000', NULL, '测试超级管理员', NULL, NULL, '性别', 'gender', 1, '测试超级管理员', '2018-07-23 11:10:28.000', 1, NULL, 0, NULL);
INSERT INTO `Sys_Dictionary` VALUES (50, '{\r\n valueField: \'Enable\',\r\n textField: \'Enable\',\r\n  containField:null \r\n}', '2018-07-23 15:36:43.000', 1, '测试超级管理员', NULL, NULL, '启用状态', 'status', 1, NULL, NULL, NULL, NULL, 0, NULL);
INSERT INTO `Sys_Dictionary` VALUES (59, '{\r\n valueField: \'IsRegregisterPhone\',\r\n textField: \'IsRegregisterPhone\',\r\n  containField:null \r\n}', '2018-08-29 15:54:21.000', 1, '测试超级管理员', NULL, NULL, '是否手机用户', 'isphone', 1, '超级管理员', '2019-11-01 10:05:12.673', 1, NULL, 0, NULL);
INSERT INTO `Sys_Dictionary` VALUES (66, NULL, '2020-12-29 21:50:16.000', 1, '超级管理员', NULL, 'SELECT Role_Id AS id,parentId,Role_Id AS [key],RoleName AS value FROM Sys_Role\r\n', '级联角色', 'tree_roles', 1, NULL, NULL, NULL, NULL, 0, NULL);

-- ----------------------------
-- Table structure for Sys_DictionaryList
-- ----------------------------
CREATE TABLE `Sys_DictionaryList`  (
  `DicList_ID` int NOT NULL,
  `CreateDate` datetime NULL,
  `CreateID` int NULL,
  `Creator` varchar(30) NULL,
  `DicName` varchar(100) NULL,
  `DicValue` varchar(100) NULL,
  `Dic_ID` int NULL,
  `Enable` tinyint NULL,
  `Modifier` varchar(30) NULL,
  `ModifyDate` datetime NULL,
  `ModifyID` int NULL,
  `OrderNo` int NULL,
  `Remark` text NULL,
  PRIMARY KEY (`DicList_ID`)
);

-- ----------------------------
-- Records of Sys_DictionaryList
-- ----------------------------
INSERT INTO `Sys_DictionaryList` VALUES (3, NULL, 1, 'admin', '否', '0', 3, NULL, '超级管理员', '2020-01-05 18:58:01.430', 1, 2, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (4, NULL, 1, 'xxx', '是', '1', 3, NULL, '超级管理员', '2020-01-05 18:58:01.383', 1, 1, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (22, '2018-06-11 18:26:05.000', 1, '测试超级管理员', '其他', '0', 30, NULL, '超级管理员', '2019-08-21 16:49:43.000', 1, 10, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (23, '2018-06-11 18:26:05.000', 1, '测试超级管理员', '成功', '1', 30, NULL, '超级管理员', '2019-08-21 16:49:43.000', 1, 100, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (24, '2018-06-12 09:41:58.000', 1, '测试超级管理员', '异常', '2', 30, NULL, '超级管理员', '2019-08-21 16:49:43.000', 1, 50, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (25, '2018-06-12 14:46:08.000', 1, '测试超级管理员', '系统', 'System', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, 100, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (26, '2018-06-12 14:47:32.000', 1, '测试超级管理员', '登陆', 'Login', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, 90, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (27, '2018-06-15 15:29:58.000', 1, '测试超级管理员', '新建', 'Add', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (28, '2018-06-15 15:29:58.000', 1, '测试超级管理员', '删除', 'Del', 31, 1, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (29, '2018-06-15 15:30:34.000', 1, '测试超级管理员', '编辑', 'Edit', 31, 1, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (37, '2018-07-10 10:51:38.000', 1, '测试超级管理员', '审核中', '0', 35, NULL, '测试超级管理员', '2018-07-10 11:02:59.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (38, '2018-07-10 10:51:38.000', 1, '测试超级管理员', '审核通过', '1', 35, NULL, '测试超级管理员', '2018-07-10 11:02:59.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (39, '2018-07-10 10:51:38.000', 1, '测试超级管理员', '审核未通过', '2', 35, NULL, '测试超级管理员', '2018-07-10 11:02:59.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (68, '2018-07-11 13:20:11.000', 1, '测试超级管理员', 'App登陆', 'ApiLogin', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (69, '2018-07-11 15:57:03.000', 1, '测试超级管理员', 'App发送验证码', 'ApiSendPIN', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (70, '2018-07-11 17:11:18.000', 1, '测试超级管理员', 'App请求异常', 'ApiException', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (71, '2018-07-11 17:11:19.000', 1, '测试超级管理员', 'PC请求异常', 'Exception', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (86, '2018-07-19 11:34:35.000', 1, '测试超级管理员', 'App首页', 'AppHome', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (89, '2018-07-20 17:35:36.000', 1, '测试超级管理员', '加入会议', 'JoinMeeting', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (90, '2018-07-23 10:04:45.000', 1, '测试超级管理员', '男', '0', 49, NULL, '测试超级管理员', '2018-07-23 11:10:28.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (91, '2018-07-23 10:04:45.000', 1, '测试超级管理员', '女', '1', 49, NULL, '测试超级管理员', '2018-07-23 11:10:28.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (92, '2018-07-23 10:44:14.000', 1, '测试超级管理员', '修改密码', 'ApiModifyPwd', 31, 0, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (93, '2018-07-23 13:51:27.000', 1, '测试超级管理员', '加入我们', 'JoinUs', 31, 0, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (96, '2018-07-23 15:36:43.000', 1, '测试超级管理员', '未启用', '0', 50, 1, '超级管理员', '2019-08-16 18:17:47.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (97, '2018-07-23 15:36:43.000', 1, '测试超级管理员', '已启用', '1', 50, 1, '超级管理员', '2019-08-16 18:17:47.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (98, '2018-07-23 15:36:43.000', 1, '测试超级管理员', '已删除', '2', 50, 1, '超级管理员', '2019-08-16 18:17:47.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (104, '2018-07-25 18:51:07.000', 1, '测试超级管理员', 'iPhone测试', 'IPhoneTest', 31, 0, '超级管理员', '2019-08-21 16:44:10.000', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (128, '2018-08-29 15:54:21.000', 1, '测试超级管理员', '是', '1', 59, 0, '超级管理员', '2019-11-01 10:05:12.677', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (129, '2018-08-29 15:54:21.000', 1, '测试超级管理员', '否', '0', 59, 1, '超级管理员', '2019-11-01 10:05:12.673', 1, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (144, '2019-08-21 16:40:50.000', 1, '超级管理员', '刷新Token', 'ReplaceToeken', 31, NULL, '超级管理员', '2019-08-21 16:44:10.000', 1, 110, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (145, '2019-08-21 16:49:43.000', 1, '超级管理员', 'Info', '3', 30, NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `Sys_DictionaryList` VALUES (422, '2020-01-05 18:58:01.433', 1, '超级管理员', 'xx11', '2', 3, 0, NULL, NULL, NULL, 2, NULL);

-- ----------------------------
-- Table structure for Sys_Log
-- ----------------------------
CREATE TABLE `Sys_Log`  (
  `Id` int NOT NULL,
  `BeginDate` datetime NULL,
  `BrowserType` varchar(200) NULL,
  `ElapsedTime` int NULL,
  `EndDate` datetime NULL,
  `ExceptionInfo` longtext NULL,
  `LogType` varchar(50) NULL,
  `RequestParameter` longtext NULL,
  `ResponseParameter` longtext NULL,
  `Role_Id` int NULL,
  `ServiceIP` varchar(100) NULL,
  `Success` int NULL,
  `Url` text NULL,
  `UserIP` varchar(100) NULL,
  `UserName` text NULL,
  `User_Id` int NULL,
  PRIMARY KEY (`Id`)
);

-- ----------------------------
-- Records of Sys_Log
-- ----------------------------

-- ----------------------------
-- Table structure for Sys_Menu
-- ----------------------------
CREATE TABLE `Sys_Menu`  (
  `Menu_Id` int NOT NULL,
  `MenuName` varchar(50) NOT NULL,
  `Auth` text NULL,
  `Icon` varchar(50) NULL,
  `Description` varchar(200) NULL,
  `Enable` tinyint NULL,
  `OrderNo` int NULL,
  `TableName` varchar(200) NULL,
  `ParentId` int NOT NULL,
  `Url` text NULL,
  `CreateDate` datetime NULL,
  `Creator` varchar(50) NULL,
  `ModifyDate` datetime NULL,
  `Modifier` varchar(50) NULL,
  `MenuType` int NULL,
  PRIMARY KEY (`Menu_Id`)
);

-- ----------------------------
-- Records of Sys_Menu
-- ----------------------------
INSERT INTO `Sys_Menu` VALUES (2, '用户管理', '[{\"text\":\"查询\",\"value\":\"Search\"}]', 'el-icon-user', NULL, 1, 1600, '.', 0, NULL, '2017-08-28 12:21:13.000', '2017-08-28 11:12:45', '2022-04-22 20:02:36.353', '超级管理员', 0);
INSERT INTO `Sys_Menu` VALUES (3, '角色管理', '[{\"text\":\"查询\",\"value\":\"Search\"},{\"text\":\"新建\",\"value\":\"Add\"},{\"text\":\"删除\",\"value\":\"Delete\"},{\"text\":\"编辑\",\"value\":\"Update\"},{\"text\":\"导出\",\"value\":\"Export\"}]', '', NULL, 1, 900, 'Sys_Role', 2, '/Sys_Role', '2017-09-12 16:20:02.000', '2017-08-28 14:19:13', '2020-12-29 21:48:16.780', '超级管理员', NULL);
INSERT INTO `Sys_Menu` VALUES (9, '用户管理', '[{\"text\":\"查询\",\"value\":\"Search\"},{\"text\":\"新建\",\"value\":\"Add\"},{\"text\":\"删除\",\"value\":\"Delete\"},{\"text\":\"编辑\",\"value\":\"Update\"},{\"text\":\"导入\",\"value\":\"Import\"},{\"text\":\"导出\",\"value\":\"Export\"},{\"text\":\"上传\",\"value\":\"Upload\"},{\"text\":\"审核\",\"value\":\"Audit\"}]', '', NULL, 1, 11110, 'Sys_User', 2, '/Sys_User', NULL, NULL, '2020-12-29 21:48:21.513', '超级管理员', NULL);
INSERT INTO `Sys_Menu` VALUES (61, '系统设置', '[{\"text\":\"查询\",\"value\":\"Search\"}]', 'el-icon-setting', NULL, 1, 1000, '系统', 0, '/', '2019-07-12 14:04:04.000', '超级管理员', '2022-04-22 20:03:03.783', '超级管理员', 0);
INSERT INTO `Sys_Menu` VALUES (62, '菜单设置', '[{\"text\":\"查询\",\"value\":\"Search\"}]', '', NULL, 1, 10, 'Sys_Menu', 61, '/sysmenu', '2019-07-12 14:04:35.000', '超级管理员', '2019-10-24 12:00:38.507', '超级管理员', NULL);
INSERT INTO `Sys_Menu` VALUES (63, '下拉框绑定设置', '[{\"text\":\"查询\",\"value\":\"Search\"},{\"text\":\"新建\",\"value\":\"Add\"},{\"text\":\"删除\",\"value\":\"Delete\"},{\"text\":\"编辑\",\"value\":\"Update\"},{\"text\":\"导出\",\"value\":\"Export\"}]', '', NULL, 1, 10, 'Sys_Dictionary', 61, '/Sys_Dictionary', '2019-07-12 14:05:58.000', '超级管理员', '2019-08-16 17:41:15.000', '超级管理员', NULL);
INSERT INTO `Sys_Menu` VALUES (64, '代码生成', '[{\"text\":\"查询\",\"value\":\"Search\"}]', 'el-icon-document', NULL, 1, 1500, '代码在线生成器', 0, '/coding', '2019-07-12 14:07:55.000', '超级管理员', '2022-04-22 20:02:56.890', '超级管理员', 0);
INSERT INTO `Sys_Menu` VALUES (65, '代码生成', '[{\"text\":\"查询\",\"value\":\"Search\"},{\"text\":\"新建\",\"value\":\"Add\"},{\"text\":\"删除\",\"value\":\"Delete\"},{\"text\":\"编辑\",\"value\":\"Update\"}]', '', NULL, 1, 10, '/', 64, '/coder', '2019-07-12 14:08:58.000', '超级管理员', '2022-04-22 20:02:27.427', '超级管理员', 0);
INSERT INTO `Sys_Menu` VALUES (71, 'vue权限管理', '[{\"text\":\"查询\",\"value\":\"Search\"},{\"text\":\"编辑\",\"value\":\"Update\"}]', 'ivu-icon ivu-icon-ios-boat', NULL, 1, 1000, 'Sys_Role1', 2, '/permission', '2019-08-10 10:25:36.000', '超级管理员', NULL, NULL, NULL);
INSERT INTO `Sys_Menu` VALUES (95, '放此节点下', '', '', NULL, 1, 1, '/', 45, '', '2020-05-05 13:20:30.740', '超级管理员', '2019-09-20 09:54:26.000', NULL, NULL);
INSERT INTO `Sys_Menu` VALUES (96, '日志管理', '[{\"text\":\"查询\",\"value\":\"Search\"},{\"text\":\"导出\",\"value\":\"Export\"}]', 'el-icon-set-up', NULL, 1, 0, '.', 0, '', '2020-11-08 21:55:27.603', '超级管理员', '2022-04-22 20:03:33.430', '超级管理员', 0);
INSERT INTO `Sys_Menu` VALUES (97, '日志管理', '[{\"text\":\"查询\",\"value\":\"Search\"},{\"text\":\"删除\",\"value\":\"Delete\"},{\"text\":\"导出\",\"value\":\"Export\"}]', '', NULL, 1, 0, 'Sys_Log', 96, '/Sys_Log', '2020-11-08 21:56:01.110', '超级管理员', '2020-11-08 21:57:03.867', '超级管理员', NULL);
INSERT INTO `Sys_Menu` VALUES (98, '消息推送', '{\"text\":\"查询\",\"value\":\"Search\"}', 'el-icon-chat-line-round', NULL, 1, 1700, '.', 0, '/signalR', '2022-05-04 12:00:00.000', '超级管理员', NULL, '超级管理员', 0);
INSERT INTO `Sys_Menu` VALUES (99, '消息推送', '{\"text\":\"查询\",\"value\":\"Search\"}', 'el-icon-chat-line-round', NULL, 1, 1700, '.', 0, '/signalR', '2022-05-04 12:00:00.000', '超级管理员', NULL, '超级管理员', 0);
INSERT INTO `Sys_Menu` VALUES (100, '消息推送', '{\"text\":\"查询\",\"value\":\"Search\"}', 'el-icon-chat-line-round', NULL, 1, 1700, '.', 0, '/signalR', '2022-05-04 12:00:00.000', '超级管理员', NULL, '超级管理员', 0);
INSERT INTO `Sys_Menu` VALUES (101, '消息推送', '{\"text\":\"查询\",\"value\":\"Search\"}', 'el-icon-chat-line-round', NULL, 1, 1700, '.', 0, '/signalR', '2022-05-04 12:00:00.000', '超级管理员', NULL, '超级管理员', 0);
INSERT INTO `Sys_Menu` VALUES (102, '消息推送', '{\"text\":\"查询\",\"value\":\"Search\"}', 'el-icon-chat-line-round', NULL, 1, 1700, '.', 0, '/signalR', '2022-05-04 12:00:00.000', '超级管理员', NULL, '超级管理员', 0);

-- ----------------------------
-- Table structure for Sys_Province
-- ----------------------------
CREATE TABLE `Sys_Province`  (
  `ProvinceId` int NOT NULL,
  `ProvinceCode` varchar(20) NOT NULL,
  `ProvinceName` varchar(30) NOT NULL,
  `RegionCode` varchar(20) NULL,
  PRIMARY KEY (`ProvinceId`)
);

-- ----------------------------
-- Records of Sys_Province
-- ----------------------------
INSERT INTO `Sys_Province` VALUES (1, '110000', '北京市', '华北');
INSERT INTO `Sys_Province` VALUES (2, '120000', '天津市', '华北');
INSERT INTO `Sys_Province` VALUES (3, '130000', '河北省', '华北');
INSERT INTO `Sys_Province` VALUES (4, '140000', '山西省', '华北');
INSERT INTO `Sys_Province` VALUES (5, '150000', '内蒙古自治区', '华北');
INSERT INTO `Sys_Province` VALUES (6, '210000', '辽宁省', '东北');
INSERT INTO `Sys_Province` VALUES (7, '220000', '吉林省', '东北');
INSERT INTO `Sys_Province` VALUES (8, '230000', '黑龙江省', '东北');
INSERT INTO `Sys_Province` VALUES (9, '310000', '上海市', '华东');
INSERT INTO `Sys_Province` VALUES (10, '320000', '江苏省', '华东');
INSERT INTO `Sys_Province` VALUES (11, '330000', '浙江省', '华东');
INSERT INTO `Sys_Province` VALUES (12, '340000', '安徽省', '华东');
INSERT INTO `Sys_Province` VALUES (13, '350000', '福建省', '华东');
INSERT INTO `Sys_Province` VALUES (14, '360000', '江西省', '华东');
INSERT INTO `Sys_Province` VALUES (15, '370000', '山东省', '华东');
INSERT INTO `Sys_Province` VALUES (16, '410000', '河南省', '华中');
INSERT INTO `Sys_Province` VALUES (17, '420000', '湖北省', '华中');
INSERT INTO `Sys_Province` VALUES (18, '430000', '湖南省', '华中');
INSERT INTO `Sys_Province` VALUES (19, '440000', '广东省', '华南');
INSERT INTO `Sys_Province` VALUES (20, '450000', '广西壮族自治区', '华南');
INSERT INTO `Sys_Province` VALUES (21, '460000', '海南省', '华南');
INSERT INTO `Sys_Province` VALUES (22, '500000', '重庆市', '西南');
INSERT INTO `Sys_Province` VALUES (23, '510000', '四川省', '西南');
INSERT INTO `Sys_Province` VALUES (24, '520000', '贵州省', '西南');
INSERT INTO `Sys_Province` VALUES (25, '530000', '云南省', '西南');
INSERT INTO `Sys_Province` VALUES (26, '540000', '西藏自治区', '西南');
INSERT INTO `Sys_Province` VALUES (27, '610000', '陕西省', '西北');
INSERT INTO `Sys_Province` VALUES (28, '620000', '甘肃省', '西北');
INSERT INTO `Sys_Province` VALUES (29, '630000', '青海省', '西北');
INSERT INTO `Sys_Province` VALUES (30, '640000', '宁夏回族自治区', '西北');
INSERT INTO `Sys_Province` VALUES (31, '650000', '新疆维吾尔自治区', '西北');
INSERT INTO `Sys_Province` VALUES (32, '710000', '台湾省', '港澳台');
INSERT INTO `Sys_Province` VALUES (33, '810000', '香港特别行政区', '港澳台');
INSERT INTO `Sys_Province` VALUES (34, '820000', '澳门特别行政区', '港澳台');
INSERT INTO `Sys_Province` VALUES (35, 'thd', '桃花岛', '东北');
INSERT INTO `Sys_Province` VALUES (43, '测试1', '测试1', '港澳台');

-- ----------------------------
-- Table structure for Sys_Role
-- ----------------------------
CREATE TABLE `Sys_Role`  (
  `Role_Id` int NOT NULL,
  `CreateDate` datetime NULL,
  `Creator` varchar(50) NULL,
  `DeleteBy` varchar(50) NULL,
  `DeptName` varchar(50) NULL,
  `Dept_Id` int NULL,
  `Enable` tinyint NULL,
  `Modifier` varchar(50) NULL,
  `ModifyDate` datetime NULL,
  `OrderNo` int NULL,
  `ParentId` int NOT NULL,
  `RoleName` varchar(50) NULL,
  PRIMARY KEY (`Role_Id`)
);

-- ----------------------------
-- Records of Sys_Role
-- ----------------------------
INSERT INTO `Sys_Role` VALUES (1, '2018-08-23 11:46:06.000', '超级管理员', NULL, '无', 0, 1, '测试超级管理员', '2018-09-06 17:08:35.000', 1000, 0, '超级管理员');
INSERT INTO `Sys_Role` VALUES (2, '2018-08-23 11:46:52.000', '超级管理员', NULL, '1', 0, 1, '超级管理员', '2019-12-08 21:30:10.000', NULL, 1, '测试管理员');
INSERT INTO `Sys_Role` VALUES (3, '2018-08-23 11:47:10.000', '超级管理员', NULL, '无', 0, 0, '超级管理员', '2019-12-08 22:03:31.000', NULL, 2, '小编x');
INSERT INTO `Sys_Role` VALUES (4, '2018-08-23 11:47:41.000', '超级管理员', NULL, '无  ', 0, 1, '超级管理员', '2019-12-08 21:11:11.000', NULL, 2, '信息员');
INSERT INTO `Sys_Role` VALUES (5, '2019-05-30 10:59:13.000', '超级管理员', NULL, '还没想好', NULL, 1, '超级管理员', '2019-12-08 21:14:23.000', NULL, 1, '主管');
INSERT INTO `Sys_Role` VALUES (7, '2019-11-20 18:00:18.000', '超级管理员', NULL, NULL, NULL, 1, '超级管理员', '2019-12-08 21:29:38.000', NULL, 1, '测试');
INSERT INTO `Sys_Role` VALUES (13, '2020-01-12 19:11:10.000', '超级管理员', NULL, NULL, NULL, 1, '超级管理员', '2020-04-26 17:26:35.000', NULL, 2, '测试1');
INSERT INTO `Sys_Role` VALUES (14, '2020-01-12 19:11:17.000', '超级管理员', NULL, NULL, NULL, 1, '超级管理员', '2020-04-26 17:24:57.000', NULL, 2, '测试2');
INSERT INTO `Sys_Role` VALUES (15, '2020-01-12 19:11:23.000', '超级管理员', NULL, NULL, NULL, 1, '', NULL, NULL, 1, '测试3');
INSERT INTO `Sys_Role` VALUES (16, '2020-01-12 19:11:30.000', '超级管理员', NULL, NULL, NULL, 1, '超级管理员', '2020-04-26 17:26:28.000', NULL, 2, '测试4');
INSERT INTO `Sys_Role` VALUES (17, '2020-01-12 19:11:37.000', '超级管理员', NULL, NULL, NULL, 1, '超级管理员', '2020-04-26 17:41:01.000', NULL, 13, '测试5');

-- ----------------------------
-- Table structure for Sys_RoleAuth
-- ----------------------------
CREATE TABLE `Sys_RoleAuth`  (
  `Auth_Id` int NOT NULL,
  `AuthValue` text NOT NULL,
  `CreateDate` datetime NULL,
  `Creator` text NULL,
  `Menu_Id` int NOT NULL,
  `Modifier` text NULL,
  `ModifyDate` datetime NULL,
  `Role_Id` int NULL,
  `User_Id` int NULL,
  PRIMARY KEY (`Auth_Id`)
);

-- ----------------------------
-- Records of Sys_RoleAuth
-- ----------------------------
INSERT INTO `Sys_RoleAuth` VALUES (1, 'Search,Add,Delete,Update,Import,Export,Upload,Audit', '2020-05-05 13:23:11.197', '超级管理员', 9, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (2, 'Search,Add,Delete,Update,Import,Export', '2020-05-05 13:23:11.197', '超级管理员', 53, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (3, 'Search,Add,Delete,Update,Import,Export,Upload,Audit', '2020-05-05 13:23:11.197', '超级管理员', 50, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (4, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 40, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (5, 'Search,Add,Delete,Update,Export', '2020-05-05 13:23:11.197', '超级管理员', 3, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (6, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 37, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (7, 'Search,Add,Delete,Update,Export,Audit', '2020-05-05 13:23:11.197', '超级管理员', 51, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (8, 'Search,Add,Delete,Update,Import,Export,Upload,Audit', '2020-05-05 13:23:11.197', '超级管理员', 59, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (9, 'Search,Add,Delete,Update', '2020-05-05 13:23:11.197', '超级管理员', 13, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (10, 'Search,Add,Delete,Update,Import,Export', '2020-05-05 13:23:11.197', '超级管理员', 44, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (11, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 24, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (12, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 35, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (13, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 60, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (14, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 58, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (15, 'Search,Add,Delete,Update,Export,Audit', '2020-05-05 13:23:11.197', '超级管理员', 68, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (16, 'Search,Add,Delete,Update,Import,Export', '2020-05-05 13:23:11.197', '超级管理员', 52, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (17, 'Search,Add,Delete,Update', '2020-05-05 13:23:11.197', '超级管理员', 65, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (18, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 62, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (19, 'Search,Add,Delete,Update,Export', '2020-05-05 13:23:11.197', '超级管理员', 63, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (20, 'Search,Add,Delete,Update,Export', '2020-05-05 13:23:11.197', '超级管理员', 54, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (21, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 94, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (22, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 42, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (23, 'Search,Add,Delete,Update,Import,Export,Upload,Audit', '2020-05-05 13:23:11.197', '超级管理员', 34, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (24, 'Search,Add,Delete,Update,Export', '2020-05-05 13:23:11.197', '超级管理员', 90, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (25, 'Search,Add,Delete,Update,Export', '2020-05-05 13:23:11.197', '超级管理员', 67, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (26, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 91, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (27, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 36, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (28, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 77, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (29, 'Search,Delete,Export', '2020-05-05 13:23:11.197', '超级管理员', 6, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (30, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 88, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (31, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 61, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (32, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 8, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (33, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 48, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (34, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 74, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (35, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 56, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (36, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 55, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (37, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 32, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (38, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 33, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (39, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 92, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (40, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 89, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (41, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 86, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (42, 'Search,Add,Delete,Update,Import,Export,Upload,Audit', '2020-05-05 13:23:11.197', '超级管理员', 84, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (43, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 29, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (44, 'Search,Add,Delete,Update,Import,Export', '2020-05-05 13:23:11.197', '超级管理员', 31, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (45, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 72, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (46, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 66, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (47, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 28, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (48, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 64, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (49, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 5, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (50, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 25, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (51, 'Search,Add,Delete,Update', '2020-05-05 13:23:11.197', '超级管理员', 93, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (52, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 85, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (53, 'Search,Add,Delete,Update,Import,Export,Upload,Audit', '2020-05-05 13:23:11.197', '超级管理员', 75, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (54, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 87, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (55, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 57, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (56, 'Search,Export,test', '2020-05-05 13:23:11.197', '超级管理员', 49, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (57, 'Search,Update', '2020-05-05 13:23:11.197', '超级管理员', 71, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (58, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 2, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);
INSERT INTO `Sys_RoleAuth` VALUES (59, 'Search', '2020-05-05 13:23:11.197', '超级管理员', 73, '超级管理员', '2020-05-05 13:23:11.197', 2, NULL);

-- ----------------------------
-- Table structure for Sys_RoleAuthData
-- ----------------------------
CREATE TABLE `Sys_RoleAuthData`  (
  `Auth_Id` int NOT NULL,
  `DataType_Id` int NULL,
  `Role_Id` int NULL,
  `User_Id` int NULL,
  `Node_Id` varchar(50) NULL,
  `LevelID` int NULL,
  `AuthValue` text NULL,
  `Creator` varchar(50) NULL,
  `CreateDate` datetime NULL,
  `Modifier` varchar(50) NULL,
  `ModifyDate` datetime NULL,
  PRIMARY KEY (`Auth_Id`)
);

-- ----------------------------
-- Records of Sys_RoleAuthData
-- ----------------------------

-- ----------------------------
-- Table structure for Sys_TableColumn
-- ----------------------------
CREATE TABLE `Sys_TableColumn`  (
  `ColumnId` int NOT NULL,
  `ApiInPut` int NULL,
  `ApiIsNull` int NULL,
  `ApiOutPut` int NULL,
  `ColSize` int NULL,
  `ColumnCNName` varchar(100) NULL,
  `ColumnName` varchar(100) NULL,
  `ColumnType` longtext NULL,
  `ColumnWidth` int NULL,
  `Columnformat` longtext NULL,
  `CreateDate` datetime NULL,
  `CreateID` int NULL,
  `Creator` varchar(200) NULL,
  `DropNo` varchar(50) NULL,
  `EditColNo` int NULL,
  `EditRowNo` int NULL,
  `EditType` varchar(200) NULL,
  `Enable` int NULL,
  `IsColumnData` int NULL,
  `IsDisplay` int NULL,
  `IsImage` int NULL,
  `IsKey` int NULL,
  `IsNull` int NULL,
  `IsReadDataset` int NULL,
  `Maxlength` int NULL,
  `Modifier` longtext NULL,
  `ModifyDate` datetime NULL,
  `ModifyID` int NULL,
  `OrderNo` int NULL,
  `Script` longtext NULL,
  `SearchColNo` int NULL,
  `SearchRowNo` int NULL,
  `SearchType` varchar(200) NULL,
  `Sortable` int NULL,
  `TableName` varchar(200) NULL,
  `Table_Id` int NULL,
  PRIMARY KEY (`ColumnId`)
);

-- ----------------------------
-- Records of Sys_TableColumn
-- ----------------------------
INSERT INTO `Sys_TableColumn` VALUES (20, NULL, NULL, NULL, NULL, '角色ID', 'Role_Id', 'int', 70, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 1, NULL, 1, 0, 1, 4, '超级管理员', '2019-12-22 14:16:42.287', 1, 1420, '', NULL, NULL, '', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (21, NULL, NULL, NULL, NULL, '父级ID', 'ParentId', 'int', 70, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, 1, '', NULL, 1, 1, NULL, 0, 0, 0, 4, '超级管理员', '2019-12-22 14:16:42.287', 1, 1410, '', NULL, NULL, '', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (22, NULL, NULL, NULL, NULL, '角色名称', 'RoleName', 'string', 90, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, 1, '', NULL, 1, 1, NULL, 0, 0, 0, 100, '超级管理员', '2019-12-22 14:16:42.287', 1, 1400, '', NULL, 1, 'text', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (23, NULL, NULL, NULL, NULL, '部门ID', 'Dept_Id', 'int', 90, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 4, '超级管理员', '2019-12-22 14:16:42.287', 1, 1390, '', NULL, NULL, '', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (24, NULL, NULL, NULL, NULL, '部门名称', 'DeptName', 'string', 90, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, 2, '', NULL, 1, 1, NULL, 0, 1, 0, 100, '超级管理员', '2019-12-22 14:16:42.287', 1, 1380, '', NULL, 1, 'text', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (25, NULL, NULL, NULL, NULL, '排序', 'OrderNo', 'int', 90, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 4, '超级管理员', '2019-12-22 14:16:42.290', 1, 1370, '', NULL, NULL, '', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (26, NULL, NULL, NULL, NULL, '创建人', 'Creator', 'string', 130, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, 4, '', NULL, 1, 1, NULL, 0, 1, 1, 100, '超级管理员', '2019-12-22 14:16:42.290', 1, 1360, '', NULL, NULL, '', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (27, NULL, NULL, NULL, NULL, '创建时间', 'CreateDate', 'DateTime', 90, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, 4, 'datetime', NULL, 1, 1, NULL, 0, 1, 1, 8, '超级管理员', '2019-12-22 14:16:42.290', 1, 1350, '', NULL, 2, 'datetime', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (28, NULL, NULL, NULL, NULL, '修改人', 'Modifier', 'string', 130, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, 5, '', NULL, 1, 1, NULL, 0, 1, 1, 100, '超级管理员', '2019-12-22 14:16:42.290', 1, 1340, '', NULL, NULL, '', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (29, NULL, NULL, NULL, NULL, '修改时间', 'ModifyDate', 'DateTime', 90, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, 5, '', NULL, 1, 1, NULL, 0, 1, 1, 8, '超级管理员', '2019-12-22 14:16:42.290', 1, 1330, '', NULL, 2, 'datetime', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (30, NULL, NULL, NULL, NULL, '', 'DeleteBy', 'string', 90, '', '2018-06-04 10:14:21.000', NULL, NULL, '', NULL, NULL, '', NULL, 0, 0, NULL, 0, 1, 0, 100, '超级管理员', '2019-12-22 14:16:42.290', 1, 1320, '', NULL, NULL, '', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (31, NULL, NULL, NULL, NULL, '是否启用', 'Enable', 'byte', 90, '', '2018-06-04 10:14:21.000', NULL, NULL, 'enable', NULL, 2, 'switch', NULL, 1, 1, NULL, 0, 1, 0, 1, '超级管理员', '2019-12-22 14:16:42.290', 1, 1375, '', NULL, 1, 'select', NULL, 'Sys_Role', 2);
INSERT INTO `Sys_TableColumn` VALUES (32, NULL, NULL, NULL, NULL, '字典ID', 'Dic_ID', 'int', 90, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 1, 0, 1, 4, '超级管理员', '2020-04-25 11:15:33.197', 1, 1300, NULL, NULL, NULL, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (33, NULL, NULL, NULL, NULL, '字典名称', 'DicName', 'string', 140, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, 1, NULL, NULL, 1, 1, NULL, 0, 0, 0, 200, '超级管理员', '2020-04-25 11:15:33.263', 1, 1290, NULL, NULL, 1, 'textarea', NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (34, NULL, NULL, NULL, NULL, '父级ID', 'ParentId', 'int', 90, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, 1, NULL, NULL, 1, 1, NULL, 0, 0, 0, 4, '超级管理员', '2020-04-25 11:15:33.263', 1, 1280, NULL, NULL, 1, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (35, NULL, NULL, NULL, NULL, '配置项', 'Config', 'string', 300, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 0, 8000, '超级管理员', '2020-04-25 11:15:33.263', 1, 1270, NULL, NULL, NULL, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (36, NULL, NULL, NULL, 8, 'sql语句', 'DbSql', 'string', 200, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, 6, 'textarea', NULL, 1, 1, NULL, 0, 1, 0, 8000, '超级管理员', '2020-04-25 11:15:33.263', 1, 1260, NULL, NULL, NULL, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (37, NULL, NULL, NULL, NULL, 'DBServer', 'DBServer', 'string', 90, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 0, 8000, '超级管理员', '2020-04-25 11:15:33.263', 1, 1250, NULL, NULL, NULL, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (38, NULL, NULL, NULL, NULL, '排序号', 'OrderNo', 'int', 90, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, 2, NULL, NULL, 1, 1, NULL, 0, 1, 0, 4, '超级管理员', '2020-04-25 11:15:33.263', 1, 1240, NULL, NULL, NULL, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (39, NULL, NULL, NULL, NULL, '字典编号', 'DicNo', 'string', 90, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, 1, NULL, NULL, 1, 1, NULL, 0, 0, 0, 200, '超级管理员', '2020-04-25 11:15:33.260', 1, 1295, NULL, NULL, 1, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (40, NULL, NULL, NULL, NULL, '备注', 'Remark', 'string', 90, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, 6, 'textarea', NULL, 1, 1, NULL, 0, 1, 0, 4000, '超级管理员', '2020-04-25 11:15:33.263', 1, 1220, NULL, NULL, NULL, '无', NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (41, NULL, NULL, NULL, NULL, '是否启用', 'Enable', 'byte', 90, NULL, '2018-06-06 14:05:43.000', NULL, NULL, 'enable', NULL, 2, 'select', NULL, 1, 1, NULL, 0, 0, 0, 1, '超级管理员', '2020-04-25 11:15:33.263', 1, 1210, NULL, NULL, 2, 'select', NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (42, NULL, NULL, NULL, NULL, NULL, 'CreateID', 'int', 90, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 0, 4, '超级管理员', '2020-04-25 11:15:33.263', 1, 1200, NULL, NULL, NULL, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (43, NULL, NULL, NULL, NULL, '创建人', 'Creator', 'string', 130, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 1, 60, '超级管理员', '2020-04-25 11:15:33.263', 1, 1190, NULL, NULL, NULL, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (44, NULL, NULL, NULL, NULL, '创建时间', 'CreateDate', 'DateTime', 150, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, 2, 'datetime', NULL, 1, 1, NULL, 0, 1, 1, 8, '超级管理员', '2020-04-25 11:15:33.263', 1, 1180, NULL, NULL, 2, 'datetime', NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (45, NULL, NULL, NULL, NULL, NULL, 'ModifyID', 'int', 90, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 0, 4, '超级管理员', '2020-04-25 11:15:33.263', 1, 1170, NULL, NULL, NULL, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (46, NULL, NULL, NULL, NULL, '修改人', 'Modifier', 'string', 130, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 1, 60, '超级管理员', '2020-04-25 11:15:33.263', 1, 1160, NULL, NULL, NULL, NULL, NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (47, NULL, NULL, NULL, NULL, '修改时间', 'ModifyDate', 'DateTime', 150, NULL, '2018-06-06 14:05:43.000', NULL, NULL, NULL, NULL, NULL, 'datetime', NULL, 1, 1, NULL, 0, 1, 1, 8, '超级管理员', '2020-04-25 11:15:33.263', 1, 1150, NULL, NULL, 2, 'datetime', NULL, 'Sys_Dictionary', 3);
INSERT INTO `Sys_TableColumn` VALUES (48, NULL, NULL, NULL, NULL, '', 'DicList_ID', 'int', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 1, 0, 1, 4, '超级管理员', '2019-08-20 10:08:56.000', 1, 1140, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (49, NULL, NULL, NULL, NULL, '数据源ID', 'Dic_ID', 'int', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, 0, '', NULL, 1, 1, NULL, 0, 1, 1, 4, '超级管理员', '2019-08-20 10:08:56.000', 1, 1130, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (50, NULL, NULL, NULL, NULL, '数据源Value', 'DicValue', 'string', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, 1, 'text', NULL, 1, 1, NULL, 0, 1, 0, 100, '超级管理员', '2019-08-20 10:08:56.000', 1, 1120, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (51, NULL, NULL, NULL, NULL, '数据源Text', 'DicName', 'string', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, 1, 'text', NULL, 1, 1, NULL, 0, 1, 0, 100, '超级管理员', '2019-08-20 10:08:56.000', 1, 1110, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (52, NULL, NULL, NULL, NULL, '排序号', 'OrderNo', 'int', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, 1, 'text', NULL, 1, 1, NULL, 0, 1, 0, 4, '超级管理员', '2019-08-20 10:08:56.000', 1, 1100, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (53, NULL, NULL, NULL, NULL, '备注', 'Remark', 'string', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, 1, 'text', NULL, 1, 1, NULL, 0, 1, 0, 2000, '超级管理员', '2019-08-20 10:08:56.000', 1, 1090, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (54, NULL, NULL, NULL, NULL, '是否可用', 'Enable', 'byte', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, 'enable', NULL, 1, 'switch', NULL, 1, 1, NULL, 0, 1, 0, 4, '超级管理员', '2019-08-20 10:08:56.000', 1, 1080, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (55, NULL, NULL, NULL, NULL, '', 'CreateID', 'int', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, NULL, '无', NULL, 1, 0, NULL, 0, 1, 0, 4, '超级管理员', '2019-08-20 10:08:56.000', 1, 1070, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (56, NULL, NULL, NULL, NULL, '创建人', 'Creator', 'string', 130, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 1, NULL, 0, 1, 1, 30, '超级管理员', '2019-08-20 10:08:56.000', 1, 1060, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (57, NULL, NULL, NULL, NULL, '创建时间', 'CreateDate', 'DateTime', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 1, NULL, 0, 1, 1, 8, '超级管理员', '2019-08-20 10:08:56.000', 1, 1050, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (58, NULL, NULL, NULL, NULL, '', 'ModifyID', 'int', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 4, '超级管理员', '2019-08-20 10:08:56.000', 1, 1040, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (59, NULL, NULL, NULL, NULL, '修改人', 'Modifier', 'string', 130, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 1, NULL, 0, 1, 0, 30, '超级管理员', '2019-08-20 10:08:56.000', 1, 1030, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (60, NULL, NULL, NULL, NULL, '修改时间', 'ModifyDate', 'DateTime', 90, '', '2018-06-06 14:12:18.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 1, NULL, 0, 1, 0, 8, '超级管理员', '2019-08-20 10:08:56.000', 1, 1020, '', NULL, NULL, '', NULL, 'Sys_DictionaryList', 4);
INSERT INTO `Sys_TableColumn` VALUES (61, NULL, NULL, NULL, NULL, NULL, 'Id', 'int', 90, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 1, 0, 1, 4, '超级管理员', '2020-03-02 20:10:13.143', 1, 10000, NULL, NULL, NULL, NULL, NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (62, NULL, NULL, NULL, 12, '日志类型', 'LogType', 'string', 80, NULL, '2018-06-11 18:22:16.000', NULL, NULL, 'log', NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 100, '超级管理员', '2020-03-02 20:10:13.143', 1, 8888, NULL, NULL, 3, 'checkbox', NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (63, NULL, NULL, NULL, NULL, '请求参数', 'RequestParameter', 'string', 70, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 20000, '超级管理员', '2020-03-02 20:10:13.147', 1, 7990, NULL, NULL, NULL, NULL, NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (64, NULL, NULL, NULL, NULL, '响应参数', 'ResponseParameter', 'string', 70, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 20000, '超级管理员', '2020-03-02 20:10:13.147', 1, 7980, NULL, NULL, NULL, NULL, NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (65, NULL, NULL, NULL, NULL, '异常信息', 'ExceptionInfo', 'string', 70, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 20000, '超级管理员', '2020-03-02 20:10:13.147', 1, 7970, NULL, NULL, NULL, NULL, NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (66, NULL, NULL, NULL, NULL, '响应状态', 'Success', 'int', 80, NULL, '2018-06-11 18:22:16.000', NULL, NULL, 'restatus', NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 4, '超级管理员', '2020-03-02 20:10:13.147', 1, 8700, NULL, NULL, 2, 'selectList', NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (67, NULL, NULL, NULL, NULL, '开始时间', 'BeginDate', 'DateTime', 140, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 8, '超级管理员', '2020-03-02 20:10:13.143', 1, 9999, NULL, NULL, 2, 'datetime', NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (68, NULL, NULL, NULL, NULL, '结束时间', 'EndDate', 'DateTime', 150, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 0, 8, '超级管理员', '2020-03-02 20:10:13.147', 1, 880, NULL, NULL, NULL, NULL, NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (69, NULL, NULL, NULL, NULL, '时长', 'ElapsedTime', 'int', 60, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 4, '超级管理员', '2020-03-02 20:10:13.147', 1, 8600, NULL, NULL, NULL, NULL, NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (70, NULL, NULL, NULL, NULL, '用户IP', 'UserIP', 'string', 90, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 200, '超级管理员', '2020-03-02 20:10:13.147', 1, 7920, NULL, NULL, 1, 'text', NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (71, NULL, NULL, NULL, NULL, '服务器IP', 'ServiceIP', 'string', 90, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 0, 200, '超级管理员', '2020-03-02 20:10:13.147', 1, 7910, NULL, NULL, 1, 'text', NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (72, NULL, NULL, NULL, NULL, '浏览器类型', 'BrowserType', 'string', 90, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 400, '超级管理员', '2020-03-02 20:10:13.147', 1, 7900, NULL, NULL, NULL, NULL, NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (73, NULL, NULL, NULL, NULL, '请求地址', 'Url', 'string', 110, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 8000, '超级管理员', '2020-03-02 20:10:13.143', 1, 9000, NULL, NULL, 1, 'text', NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (74, NULL, NULL, NULL, NULL, '用户ID', 'User_Id', 'int', 90, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 0, 4, '超级管理员', '2020-03-02 20:10:13.147', 1, 7880, NULL, NULL, NULL, 'text', NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (75, NULL, NULL, NULL, NULL, '用户名称', 'UserName', 'string', 90, NULL, '2018-06-11 18:22:16.000', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, 1, NULL, 0, 1, 0, 8000, '超级管理员', '2020-03-02 20:10:13.143', 1, 9100, NULL, NULL, NULL, NULL, NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (76, NULL, NULL, NULL, NULL, '角色ID', 'Role_Id', 'int', 90, NULL, '2018-06-11 18:22:16.000', NULL, NULL, 'roles', NULL, NULL, NULL, NULL, 1, 0, NULL, 0, 1, 0, 4, '超级管理员', '2020-03-02 20:10:13.147', 1, 7860, NULL, NULL, 2, 'select', NULL, 'Sys_Log', 5);
INSERT INTO `Sys_TableColumn` VALUES (77, NULL, NULL, NULL, NULL, '', 'User_Id', 'int', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 1, 0, 1, 4, 'zs', '2020-05-01 16:36:53.830', 3362, 7850, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (78, NULL, NULL, NULL, NULL, '', 'Dept_Id', 'int', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 4, 'zs', '2020-05-01 16:36:53.833', 3362, 7840, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (79, 0, NULL, 1, NULL, '部门', 'DeptName', 'string', 150, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 0, 'text', NULL, 1, 0, NULL, 0, 1, 0, 300, 'zs', '2020-05-01 16:36:53.833', 3362, 7830, '', NULL, 2, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (80, 0, 0, 1, NULL, '角色', 'Role_Id', 'int', 150, '', '2018-06-14 16:44:15.000', NULL, NULL, 'roles', NULL, 2, 'select', NULL, 1, 1, NULL, 0, 0, 0, 4, 'zs', '2020-05-01 16:36:53.833', 3362, 7820, '', NULL, 2, 'select', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (81, NULL, NULL, NULL, NULL, '', 'RoleName', 'string', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 0, '', NULL, 1, 0, NULL, 0, 0, 0, 300, 'zs', '2020-05-01 16:36:53.833', 3362, 7810, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (82, 1, 0, 1, NULL, '帐号', 'UserName', 'string', 120, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 1, '', NULL, 1, 1, NULL, 0, 0, 1, 200, 'zs', '2020-05-01 16:36:53.767', 3362, 7945, '', NULL, 1, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (83, 1, 0, NULL, NULL, '密码', 'UserPwd', 'string', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 0, 0, NULL, 0, 1, 0, 400, 'zs', '2020-05-01 16:36:53.833', 3362, 7790, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (84, NULL, NULL, NULL, NULL, '真实姓名', 'UserTrueName', 'string', 150, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 1, 'text', NULL, 1, 1, NULL, 0, 0, 0, 40, 'zs', '2020-05-01 16:36:53.833', 3362, 7792, '', NULL, 1, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (85, NULL, NULL, NULL, NULL, '地址', 'Address', 'string', 190, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 0, 'text', NULL, 1, 0, NULL, 0, 1, 0, 400, 'zs', '2020-05-01 16:36:53.837', 3362, 7270, '', NULL, 4, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (86, NULL, NULL, NULL, NULL, '电话', 'Mobile', 'string', 140, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 0, 'text', NULL, 1, 0, NULL, 0, 1, 0, 200, 'zs', '2020-05-01 16:36:53.837', 3362, 7260, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (87, NULL, NULL, NULL, NULL, 'Email', 'Email', 'string', 140, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 0, 'mail', NULL, 1, 0, NULL, 0, 1, 0, 200, 'zs', '2020-05-01 16:36:53.837', 3362, 7250, '', NULL, 4, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (88, NULL, NULL, NULL, NULL, '', 'Tel', 'string', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 40, 'zs', '2020-05-01 16:36:53.833', 3362, 7740, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (89, NULL, NULL, NULL, 12, '备注', 'Remark', 'string', 180, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 7, 'textarea', NULL, 1, 0, NULL, 0, 1, 0, 400, 'zs', '2020-05-01 16:36:53.837', 3362, 7230, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (90, NULL, NULL, NULL, NULL, '排序号', 'OrderNo', 'int', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 0, 'text', NULL, 1, 0, NULL, 0, 1, 0, 4, 'zs', '2020-05-01 16:36:53.837', 3362, 7220, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (91, NULL, NULL, NULL, NULL, '是否可用', 'Enable', 'byte', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, 'enable', NULL, 4, 'select', NULL, 1, 1, NULL, 0, 0, 0, 1, 'zs', '2020-05-01 16:36:53.833', 3362, 7670, '', NULL, 4, 'select', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (92, NULL, NULL, NULL, NULL, '', 'CreateID', 'int', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 4, 'zs', '2020-05-01 16:36:53.833', 3362, 7700, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (93, NULL, NULL, NULL, NULL, '创建人', 'Creator', 'string', 130, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 6, '', NULL, 1, 1, NULL, 0, 1, 1, 400, 'zs', '2020-05-01 16:36:53.833', 3362, 7690, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (94, NULL, NULL, NULL, NULL, '注册时间', 'CreateDate', 'DateTime', 150, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, 6, '', NULL, 1, 1, NULL, 0, 1, 1, 8, 'zs', '2020-05-01 16:36:53.833', 3362, 7780, '', NULL, 5, 'datetime', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (95, NULL, NULL, NULL, NULL, '', 'ModifyID', 'int', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 4, 'zs', '2020-05-01 16:36:53.833', 3362, 7670, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (96, NULL, NULL, NULL, NULL, '修改人', 'Modifier', 'string', 130, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 1, 400, 'zs', '2020-05-01 16:36:53.837', 3362, 7660, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (97, NULL, NULL, NULL, NULL, '修改时间', 'ModifyDate', 'DateTime', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, 'datetime', NULL, 1, 1, NULL, 0, 1, 1, 8, 'zs', '2020-05-01 16:36:53.837', 3362, 7650, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (98, NULL, NULL, NULL, NULL, '审核状态', 'AuditStatus', 'int', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, 'audit', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 4, 'zs', '2020-05-01 16:36:53.837', 3362, 7640, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (99, NULL, NULL, NULL, NULL, '审核人', 'Auditor', 'string', 90, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 400, 'zs', '2020-05-01 16:36:53.837', 3362, 7630, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (100, NULL, NULL, NULL, NULL, '审核时间', 'AuditDate', 'DateTime', 150, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 8, 'zs', '2020-05-01 16:36:53.837', 3362, 7620, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (101, NULL, NULL, NULL, NULL, '最后登陆时间', 'LastLoginDate', 'DateTime', 150, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 8, 'zs', '2020-05-01 16:36:53.837', 3362, 7610, '', NULL, 5, 'datetime', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (102, NULL, NULL, NULL, NULL, '最后密码修改时间', 'LastModifyPwdDate', 'DateTime', 150, '', '2018-06-14 16:44:15.000', NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, 0, 1, 0, 8, 'zs', '2020-05-01 16:36:53.837', 3362, 7600, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (114, NULL, NULL, NULL, NULL, '头像', 'HeadImageUrl', 'string', 150, '', NULL, NULL, NULL, '', NULL, 9, 'img', NULL, 1, 1, 1, NULL, NULL, 0, 400, 'zs', '2020-05-01 16:36:53.833', 3362, 7842, '', NULL, NULL, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (429, 1, 0, NULL, NULL, '手机号', 'PhoneNo', 'string', 150, '', NULL, NULL, NULL, '', NULL, NULL, '', NULL, 1, 0, NULL, NULL, NULL, 0, 22, 'zs', '2020-05-01 16:36:53.833', 3362, 7760, '', NULL, 3, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (431, NULL, NULL, NULL, NULL, 'Token', 'Token', 'string', 180, '', NULL, NULL, NULL, '', NULL, 0, '', NULL, 1, 0, NULL, NULL, 1, 0, 1000, 'zs', '2020-05-01 16:36:53.833', 3362, 7810, '', NULL, 2, '', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (506, NULL, NULL, NULL, NULL, '性别', 'Gender', 'int', 100, '', NULL, NULL, NULL, 'gender', NULL, 4, 'select', NULL, 1, 1, NULL, NULL, 1, 0, 4, 'zs', '2020-05-01 16:36:53.830', 3362, 7843, '', NULL, 1, 'select', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (654, NULL, NULL, NULL, NULL, '登陆设备类型', 'AppType', 'int', 150, '', NULL, NULL, NULL, 'ut', NULL, 0, '', NULL, 1, 0, NULL, NULL, 1, 0, 4, 'zs', '2020-05-01 16:36:53.833', 3362, 7809, '', NULL, 3, 'selectList', NULL, 'Sys_User', 6);
INSERT INTO `Sys_TableColumn` VALUES (659, NULL, NULL, NULL, NULL, '手机用户', 'IsRegregisterPhone', 'int', 120, '', NULL, NULL, NULL, 'isphone', NULL, 2, 'select', NULL, 1, 0, NULL, NULL, 0, 0, 4, 'zs', '2020-05-01 16:36:53.833', 3362, 7771, '', NULL, 3, 'select', NULL, 'Sys_User', 6);

-- ----------------------------
-- Table structure for Sys_TableInfo
-- ----------------------------
CREATE TABLE `Sys_TableInfo`  (
  `Table_Id` int NOT NULL,
  `CnName` varchar(50) NULL,
  `ColumnCNName` varchar(100) NULL,
  `DBServer` text NULL,
  `DataTableType` varchar(200) NULL,
  `DetailCnName` varchar(200) NULL,
  `DetailName` varchar(200) NULL,
  `EditorType` varchar(100) NULL,
  `Enable` int NULL,
  `ExpressField` varchar(200) NULL,
  `FolderName` varchar(200) NULL,
  `Namespace` varchar(200) NULL,
  `OrderNo` int NULL,
  `ParentId` int NULL,
  `RichText` varchar(100) NULL,
  `SortName` varchar(50) NULL,
  `TableName` varchar(50) NULL,
  `TableTrueName` varchar(100) NULL,
  `UploadField` varchar(100) NULL,
  `UploadMaxCount` int NULL,
  PRIMARY KEY (`Table_Id`)
);

-- ----------------------------
-- Records of Sys_TableInfo
-- ----------------------------
INSERT INTO `Sys_TableInfo` VALUES (2, '角色管理', '角色管理', NULL, NULL, NULL, NULL, NULL, 0, 'RoleName', 'System', 'VOL.System', NULL, 8, NULL, NULL, 'Sys_Role', 'Sys_Role', NULL, NULL);
INSERT INTO `Sys_TableInfo` VALUES (3, '字典数据', '字典数据', NULL, NULL, '字典明细', 'Sys_DictionaryList', NULL, 0, 'DicName', 'System', 'VOL.System', NULL, 11, NULL, NULL, 'Sys_Dictionary', 'Sys_Dictionary', NULL, NULL);
INSERT INTO `Sys_TableInfo` VALUES (4, '字典明细', '字典明细', NULL, NULL, NULL, NULL, NULL, 0, NULL, 'System', 'VOL.System', NULL, 11, NULL, NULL, 'Sys_DictionaryList', NULL, NULL, NULL);
INSERT INTO `Sys_TableInfo` VALUES (5, '系统日志', '系统日志', NULL, NULL, NULL, NULL, NULL, 0, NULL, 'System', 'VOL.System', NULL, 10, NULL, NULL, 'Sys_Log', 'Sys_Log', NULL, NULL);
INSERT INTO `Sys_TableInfo` VALUES (6, NULL, '用户管理', NULL, NULL, NULL, NULL, NULL, 0, 'UserName', 'System', 'VOL.System', NULL, 8, NULL, '', 'Sys_User', 'Sys_User', 'HeadImageUrl', 1);
INSERT INTO `Sys_TableInfo` VALUES (8, '用户基础信息', '用户基础信息', NULL, NULL, NULL, NULL, NULL, 0, NULL, 'System', 'VOL.System', 200, 0, NULL, NULL, '无', NULL, NULL, NULL);
INSERT INTO `Sys_TableInfo` VALUES (10, '日志管理', '日志管理', NULL, NULL, NULL, NULL, NULL, 0, NULL, 'System', 'VOL.System', NULL, 0, NULL, '170', '日志管理', NULL, NULL, NULL);
INSERT INTO `Sys_TableInfo` VALUES (11, '配置管理', '配置管理', NULL, NULL, NULL, NULL, NULL, 0, NULL, 'System', 'VOL.System', NULL, 0, NULL, '250', '配置管理', NULL, NULL, NULL);

-- ----------------------------
-- Table structure for Sys_User
-- ----------------------------
CREATE TABLE `Sys_User`  (
  `User_Id` int NOT NULL,
  `Address` varchar(200) NULL,
  `AppType` int NULL,
  `AuditDate` datetime NULL,
  `AuditStatus` int NULL,
  `Auditor` varchar(200) NULL,
  `CreateDate` datetime NULL,
  `CreateID` int NULL,
  `Creator` varchar(200) NULL,
  `DeptName` varchar(150) NULL,
  `Dept_Id` int NULL,
  `Email` varchar(100) NULL,
  `Enable` tinyint NOT NULL,
  `Gender` int NULL,
  `HeadImageUrl` varchar(200) NULL,
  `IsRegregisterPhone` int NOT NULL,
  `LastLoginDate` datetime NULL,
  `LastModifyPwdDate` datetime NULL,
  `Mobile` varchar(100) NULL,
  `Modifier` varchar(200) NULL,
  `ModifyDate` datetime NULL,
  `ModifyID` int NULL,
  `OrderNo` int NULL,
  `Role_Id` int NOT NULL,
  `RoleName` varchar(150) NOT NULL,
  `PhoneNo` varchar(11) NULL,
  `Remark` varchar(200) NULL,
  `Tel` varchar(20) NULL,
  `UserName` varchar(100) NOT NULL,
  `UserPwd` varchar(200) NULL,
  `UserTrueName` varchar(20) NOT NULL,
  `Token` text NULL,
  PRIMARY KEY (`User_Id`)
);

-- ----------------------------
-- Records of Sys_User
-- ----------------------------
INSERT INTO `Sys_User` VALUES (1, '北京市西城区', 1, '2019-08-18 00:54:06.000', 1, '超级管理员', '2012-06-10 11:10:03.000', NULL, NULL, NULL, 0, '283591387@qq.com', 1, 1, 'Upload/Tables/Sys_User/202004271001535915/04.jpg', 0, '2017-08-28 09:58:55.000', '2019-12-14 15:14:22.730', NULL, '超级管理员', '2020-04-27 10:02:10.000', 1, 0, 1, '超级管理员', '13888888888', '~还没想好...', NULL, 'admin', 'j79rYYvCz4vdhcboB1Ausg==', '超级管理员', 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJqdGkiOiIxIiwiaWF0IjoiMTY2MDUzMzE5MCIsIm5iZiI6IjE2NjA1MzMxOTAiLCJleHAiOiIxNjYwNTQwMzkwIiwiaXNzIjoidm9sLmNvcmUub3duZXIiLCJhdWQiOiJ2b2wuY29yZSJ9.so3yK9JSYA0YsFmKDO_yM2pap9DF3ze-W1Kn2-KTmXs');
INSERT INTO `Sys_User` VALUES (3362, '北京市还没注册', 1, '2019-08-18 00:54:06.000', 1, '超级管理员', '2019-08-13 14:24:27.000', NULL, NULL, NULL, NULL, NULL, 0, 0, 'Upload/Tables/Sys_User/201912141113355553/07.jpg', 1, NULL, '2019-09-22 23:03:33.580', '01012345678', 'zs', '2020-05-01 16:37:19.000', 3362, NULL, 2, '测试管理员', NULL, 'null', NULL, 'admin666', 'j79rYYvCz4vdhcboB1Ausg==', 'zs', 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJqdGkiOiIzMzYyIiwiaWF0IjoiMTU4ODQxMTc4MSIsIm5iZiI6IjE1ODg0MTE3ODEiLCJleHAiOiIxNTg4NDE4OTgxIiwiaXNzIjoidm9sLmNvcmUub3duZXIiLCJhdWQiOiJ2b2wuY29yZSJ9.CfH7pDGNTqMTxs1oHtT9jyQO7eOMZDFd00F1eJ06S4I');
INSERT INTO `Sys_User` VALUES (3366, NULL, 1, NULL, NULL, NULL, '2019-11-25 16:03:43.000', 1, '超级管理员', NULL, NULL, NULL, 1, 0, 'Upload/Tables/Sys_User/201912082213149562/head1.jpg', 0, NULL, NULL, NULL, '超级管理员', '2020-04-04 12:41:25.000', 1, NULL, 15, '测试3', NULL, NULL, NULL, 'test123', '1nC8gJ2R7slXiotmNrLCEA==', 'test123', 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJqdGkiOiIzMzY2IiwiaWF0IjoiMTU3NDY2OTAzMyIsIm5iZiI6IjE1NzQ2NjkwMzMiLCJleHAiOiIxNTc0Njc2MjMzIiwiaXNzIjoidm9sLmNvcmUub3duZXIiLCJhdWQiOiJ2b2wuY29yZSJ9.MZFrEsYLMy5zH4ZfXUz_wwr62hJkeQsX7CJyg_x_fxg');
INSERT INTO `Sys_User` VALUES (3367, NULL, NULL, NULL, NULL, NULL, '2020-04-26 17:19:34.000', 1, '超级管理员', NULL, NULL, NULL, 0, 0, NULL, 1, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 14, '测试2', NULL, '1', NULL, 'user2', 'aPuAteBy8iDwlNvTNPGqzA==', '角色帐号2', NULL);
INSERT INTO `Sys_User` VALUES (3368, NULL, NULL, NULL, NULL, NULL, '2020-04-26 17:20:41.000', 1, '超级管理员', NULL, NULL, NULL, 1, 0, NULL, 1, NULL, NULL, NULL, 'zs', '2020-05-01 16:34:25.000', 3362, NULL, 2, '测试管理员', NULL, NULL, NULL, 'user2_1', 'FVUjlxZXEhBaFk1425xDSw==', '角色帐号2_1', NULL);
INSERT INTO `Sys_User` VALUES (3369, NULL, NULL, NULL, NULL, NULL, '2020-04-26 17:24:15.000', 1, '超级管理员', NULL, NULL, NULL, 1, 0, NULL, 1, NULL, NULL, NULL, 'zs', '2020-05-01 20:56:05.000', 3362, NULL, 13, '测试1', NULL, NULL, NULL, 'user1_1', 'LwCgs8V3buuNG1Tmsoa2Ow==', '测试帐号1_1', NULL);
INSERT INTO `Sys_User` VALUES (3380, NULL, NULL, NULL, NULL, NULL, '2020-05-01 16:43:45.000', 1, '超级管理员', NULL, NULL, NULL, 1, 0, NULL, 1, NULL, NULL, NULL, '超级管理员', '2020-05-01 20:49:41.000', 1, NULL, 1, '超级管理员', NULL, NULL, NULL, '1231', 'Z~PIbBMR_qYqiN5dnp6zHg==', '31', NULL);
INSERT INTO `Sys_User` VALUES (4378, NULL, NULL, NULL, NULL, NULL, '2020-05-01 20:56:16.000', 3362, 'zs', NULL, NULL, NULL, 1, 0, NULL, 1, NULL, NULL, NULL, 'zs', '2020-05-01 21:08:04.000', 3362, NULL, 4, '信息员', NULL, NULL, NULL, '111', 'BshtCHSBJ_JxFWc9KnNOXw==', '11', NULL);

-- ----------------------------
-- Table structure for Sys_WorkFlow
-- ----------------------------
CREATE TABLE `Sys_WorkFlow`  (
  `WorkFlow_Id` char(36) NOT NULL,
  `WorkName` varchar(200) NOT NULL COMMENT '流程名称',
  `WorkTable` varchar(200) NOT NULL COMMENT '表名',
  `WorkTableName` varchar(200) NULL COMMENT '功能菜单',
  `NodeConfig` longtext NULL COMMENT '节点信息',
  `LineConfig` longtext NULL COMMENT '连接配置',
  `Remark` text NULL COMMENT '备注',
  `CreateDate` datetime NULL,
  `CreateID` int NULL,
  `Creator` varchar(30) NULL,
  `Enable` tinyint NULL,
  `Modifier` varchar(30) NULL,
  `ModifyDate` datetime NULL,
  `ModifyID` int NULL,
  PRIMARY KEY (`WorkFlow_Id`)
);

-- ----------------------------
-- Records of Sys_WorkFlow
-- ----------------------------

-- ----------------------------
-- Table structure for Sys_WorkFlowStep
-- ----------------------------
CREATE TABLE `Sys_WorkFlowStep`  (
  `WorkStepFlow_Id` char(36) NOT NULL,
  `WorkFlow_Id` char(36) NULL COMMENT '流程主表id',
  `StepId` varchar(100) NULL COMMENT '流程节点Id',
  `StepName` varchar(200) NULL COMMENT '节点名称',
  `StepType` int NULL COMMENT '节点类型(1=按用户审批,2=按角色审批)',
  `StepValue` int NULL COMMENT '审批用户id或角色id',
  `OrderId` int NULL,
  `Remark` text NULL COMMENT '备注',
  `CreateDate` datetime NULL,
  `CreateID` int NULL,
  `Creator` varchar(30) NULL,
  `Enable` tinyint NULL,
  `Modifier` varchar(30) NULL,
  `ModifyDate` datetime NULL,
  `ModifyID` int NULL,
  PRIMARY KEY (`WorkStepFlow_Id`)
);

-- ----------------------------
-- Records of Sys_WorkFlowStep
-- ----------------------------

-- ----------------------------
-- Table structure for Sys_WorkFlowTable
-- ----------------------------
CREATE TABLE `Sys_WorkFlowTable`  (
  `WorkFlowTable_Id` char(36) NOT NULL,
  `WorkFlow_Id` char(36) NULL,
  `WorkName` varchar(200) NULL,
  `WorkTableKey` varchar(200) NULL COMMENT '表主键id',
  `WorkTable` varchar(200) NULL COMMENT '表名',
  `WorkTableName` varchar(200) NULL COMMENT '表中文名',
  `CurrentOrderId` int NULL,
  `AuditStatus` int NULL,
  `CreateDate` datetime NULL,
  `CreateID` int NULL,
  `Creator` varchar(30) NULL,
  `Enable` tinyint NULL,
  `Modifier` varchar(30) NULL,
  `ModifyDate` datetime NULL,
  `ModifyID` int NULL,
  PRIMARY KEY (`WorkFlowTable_Id`)
);

-- ----------------------------
-- Records of Sys_WorkFlowTable
-- ----------------------------

-- ----------------------------
-- Table structure for Sys_WorkFlowTableStep
-- ----------------------------
CREATE TABLE `Sys_WorkFlowTableStep`  (
  `Sys_WorkFlowTableStep_Id` char(36) NOT NULL,
  `WorkFlowTable_Id` char(36) NOT NULL,
  `WorkFlow_Id` char(36) NULL,
  `StepId` varchar(100) NULL,
  `StepName` varchar(200) NULL,
  `StepType` int NULL,
  `StepValue` int NULL,
  `OrderId` int NULL,
  `AuditId` int NULL COMMENT '审核人id',
  `Auditor` varchar(50) NULL COMMENT '审核人',
  `AuditStatus` int NULL COMMENT '审核状态',
  `AuditDate` datetime NULL,
  `Remark` text NULL,
  `CreateDate` datetime NULL,
  `CreateID` int NULL,
  `Creator` varchar(30) NULL,
  `Enable` tinyint NULL,
  `Modifier` varchar(30) NULL,
  `ModifyDate` datetime NULL,
  `ModifyID` int NULL,
  PRIMARY KEY (`Sys_WorkFlowTableStep_Id`)
);

-- ----------------------------
-- Records of Sys_WorkFlowTableStep
-- ----------------------------

SET FOREIGN_KEY_CHECKS = 1;
