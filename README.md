## Vue + .NetCore前后端分离，支持对前端、后台基础业务代码扩展的快速发开框架

## 框架核心
 - 快速开发(基础功能全部由代码生成器生成)
 - 支持前端、后台自定义业务代码扩展,后台提供了大量常用扩展与通用类
 - 前端、后台提供了近300个扩展方法与属性,开发人员可在此功能上编写扩展自定义业务代码
 - 代码生成(代码生成器可直接生成主/从表前后端业务代码,有30多种属性可在线配置生成的代码)
 - 前端table自动转换key/value
 - 前端表单select/checkbox自动绑定数据源,不需要写任何代码
 - 支持(主从表)一对一前后端代码全自动生成、并支持数据源自动绑定与业务代码扩展,不需要写任何代码
 - 支持一对多从表自定义扩展(不限从表类型与从表数量) , 一对多从表使用扩展可轻松实现
 - 如果能上手框架，可以体会到不用996,更不用掉头发的感觉^_^

## 框架适用范围 
 - 前后端分离项目
 - 编写各种后台restful api接口。后台基础代码由代码生成器完成,在生成的代码上继续编写业务即可
 - 前端表单开发(直接上手看demo即可)
 - 配合app做H5或全h5开发
 - 发布静态(h5)页面,框架已经提供了demo
 - 在现有的代码生成器功能上，继续定制开发代码生成器功能,解决重复性工作
## 框架开发依赖环境
 - 后台：VS2019 、.NetCore3.1 、EFCore3.1、JWT、Dapper、Autofac、SqlServer/MySql、Redis(可选,默认使用内置IMemory)
 - 前端：VsCode、Vue2.0（webpack、node.js,如果没有此环境自行搜索:vue webpack npm)、vuex、axios、promise、iview、element-ui
 
## 项目启动与上手
 - http://www.volcore.xyz/document/guide

## 框架2.0已更新(部分新增功能截图)
增加切换皮肤功能
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/home_them.png)  
增加可复用的后台请求参数校验
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/validator.png)  
增加树形菜单与代码生成页面使用
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/x7tree.png)  
增加文本编辑器直接发布静态页面功能
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/editor.png)  
增加真实可用的一对多从表(不限从表数量)扩展
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/multi.png)  
图表
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/charts.png)  
## 已上线项目部份截图(H5)
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/x1.png)  

## 已上线项目部份截图(电商交易)
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/x3.png)  
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/x4.png)  
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/x5.png)  
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/x6.png)  
其他功能。。。。。


 - 1、使用cmd命令切换至前端Vue项目.../VOL.Vue路径下,执行npm install命令(只有从来没执行过此命令的才执行npm install)
 - 2、运行后端项目：在后端项目路径.../VOL.WebApi/运行dev_run.bat端口设置的是9991,运行前先看appsettings.josn配置属性说明
 - 3、运行前端项目：在前端Vue项目路径.../VOL.Vue/运行run.bat（每次启动会进行编译，这个时间可能会有点长）
 - 4、输入http://localhost:8080访问  
## 功能介绍
![功能介绍](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/func.png)  
 
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/home.png)  

## 1、只读基础表单
整个只读的基础表单的所有前后端代码，全部由代码生成器生成，代码生成器中几乎不需要配置，并支持并后端业务代码扩展，直接生成代码后，配置菜单权限即可
![Home](/imgs/table1.png)  

## 2、自动绑定下拉框数据表单
整个自动绑定下拉框数据表单的所有前后端代码，全部由代码生成器生成，并支持并后端业务代码扩展，在代码生成器中只需要指定数据源编号，页面加载时会根据编号自动加载数据源并绑定  
![Home](/imgs/table2.png)  

## 3、启用图片支持、审核表单
整个启用图片支持、审核表单的所有前后端代码，全部由代码生成器生成，并支持并后端业务代码扩展，审核功能需要在菜单配置权限、代码生成器中勾选启用图片支持
![Home](/imgs/table3.png)  

## 4、高级查询
整个表单的所有前后端代码，全部由代码生成器生成，并支持并后端业务代码扩展，查询字段、类型(下拉框、日期、TextArea等)、所在行与列都由代码生成器完成，不需要写任何代码  
    ![Home](/imgs/tablesearch4.png)  
    
## 5、单表新建、编辑
单表新建、编辑所有前后端代码，全部由代码生成器生成，并支持并后端业务代码扩展，新建、编辑字段、类型(下拉框、日期、TextArea等)、所在行与列、字段是否只读、标签显示的长度等都由代码生成器完成，不需要写任何代码  
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/editTbale1.png)  

## 6、主从表新建、编辑
主从表新建、编辑所有前后端代码，全部由代码生成器生成，并支持并后端业务代码扩展，新建、编辑从表配置、字段、类型(下拉框、日期、TextArea等)、所在行与列、字段是否只读、标签显示的长度等都由代码生成器完成，不需要写任何代码  
![Home](/imgs/editTbale2.png)  

## 7、单列、多列Form表单
单列、多列Form表单，已封装成组件，并且支持组件扩展。可配置显示的列的数量、是否只读、列的数据类型(日期、下拉框、TextArea、列宽、自动绑定数据源、图片上传等)， 这些只需要配置JSON格式即可使用  
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/form2.png)  

## 8、可配置的Table(自动/手动加载table数据、自动绑定数据源、编辑功能)
单列、多列Form表单，已封装成组件，并且支持组件扩展。可配置显示的列的数量、是否只读、列的数据类型(日期、下拉框、TextArea、列宽、自动绑定数据源、图片上传等)， 这些只需要配置JSON格式即可使用  

从后台加载数据、自动绑定数据
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/loadtable.png)  

可编辑的table，手动绑定数据、自动绑定数据源
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/form3.png)  

表单与table混合使用
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/table+form.png)  

## 9、excel导入
excel导入整个页面都由代码生成器生成，导入的字段、字段是否必填，下载模板也由代码生成器上配置(自己根据实际需要决定是否采用此方法)，导入时会验证是否为空与数据的合法性，逻辑校验自己实现扩展方法即可  
![Home](/imgs/importTable1.png)  

## 10、前端、后台业务代码扩展
只需要根据自己的业务实现前端、后台代码扩展方法即可。后台大部分都采用的委托扩展方法，这里只截了一张图数据加载事件的扩展方法，完整方法从Demo上获取
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/extend.png)  

## 11、H5开发
H5只是做了一个简单的Demo,如果你有H5开发经验，请忽略，如果你没有H5开发经验，<a title="H5开发看这里" href="http://132.232.2.109/app/guide" target="_blank">可看看这里</a>
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/h5.jpg)  

## 8、权限分配
目前只实现了对用户的角色的Action进行权限分配
![Home](/imgs/auth.png)  

## 13、菜单管理
 默认8种权限，可自行定义其他权限(代码生成器完后，直接在菜单上配置url(url路径为自动生成前端的router-&gt;path,从此处复制过过即可))
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/menu.png)  

## 14、个人中心
个人中心目前只开发了页面与修改密码，其他功能自行根据需要实现
![Home](https://github.com/cq-panda/Vue.NetCore/blob/master/imgs/user.png)  

## 15、代码生成器
代码生成器提供了20多种可配置的属性，可灵活配置显示、查询、编辑、导入、导出、主从关系等功能<a href="http://132.232.2.109/document/coder">点击看代码生成器文档</a>
![Home](/imgs/coder.png)  

其他功能。。。。。

## 框架预览
 - 框架内置了大量的通用组件可直接使用,并内置了基于本框架定制开发的代码生成器，尽量避免重复性代码编写。
 - 框架不仅仅是快速开发，更多的是倾向于业务代码扩展的编写与代码规范。
 - 如果有什么问题或建议，提issue或加QQ：283591387
 - QQ交流群：45221949
 - 如果你觉得框架对你有用，帮忙点个星，非常感谢!
 - demo服务器是腾讯云linux服务器带宽1M，多人访问会出现延迟情况
 - 
 - demo地址：http://www.volcore.xyz
 - 帐号：admin666密码：123456（本地超级管理员帐号：admin密码123456)
 - github地址：https://github.com/cq-panda/vue.netcore
 - 框架文档：http://www.volcore.xyz/document/guide
 - 框架更新日志：http://www.volcore.xyz/document/log
 
