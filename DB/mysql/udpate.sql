ALTER TABLE `sys_tableinfo`
ADD COLUMN `TableSchema`  varchar(100) CHARACTER SET latin1 COLLATE latin1_swedish_ci NULL DEFAULT NULL AFTER `SortName`;

