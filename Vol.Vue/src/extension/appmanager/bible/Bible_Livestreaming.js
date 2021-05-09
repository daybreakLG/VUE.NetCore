//author:jxx
//此处是对表单的方法，组件，权限操作按钮等进行任意扩展(方法扩展可参照SellOrder.js)
let extension = {
    components: {//动态扩充组件或组件路径
        //表单header、content、footer对应位置扩充的组件
        gridHeader: '',//{ template: "<div>扩展组xx件</div>" },
        gridBody: '',
        gridFooter: '',
        //弹出框(修改、编辑、查看)header、content、footer对应位置扩充的组件
        modelHeader: '',
        modelBody: '',
        modelFooter: ''
    },
    buttons: { view: [], box: [], detail: [] },//扩展的按钮
    methods: {//事件扩展
        onInit() {
            //处理编辑数据 
            this.editFormOptions.forEach(x => {
                x.forEach(item => {
                    //跟指定的编辑字段加事件
                    if (item.field == 'Url') {
                        item.fileTypes = ["jpg", "jpeg", "png", "bmp", "gif", "webp", "ico"];
                        // item.autoUpload = false;
                        item.uploadBefore = (files) => {
                            //上传七牛
                            this.dataapi.uploader(files, this.editFormFileds, item.field, "img");
                            return false;
                        }
                    }
                })
            })
        }
    }
};
export default extension;