<template>
  <div class="content">
    <Tabs>
      <TabPane label="赞助页编辑" icon="ios-link">
        <div style="padding-top:15px">
          <VolForm ref="myform" :label-width="90" :formFileds="formFileds1" :formRules="formRules1"></VolForm>
          <div class="v-kind">
            <label class="ivu-form-item-label" style="width: 90px;">内 容：</label>
            <div>
              <kind-editor ref="editor" :content="content" height="400px"></kind-editor>
            </div>
          </div>
        </div>
      </TabPane>
    </Tabs>
  </div>
</template>
<script>
import VolBox from "@/components/basic/VolBox.vue";
 import VolHeader from "@/components/basic/VolHeader.vue";
import VolForm from "@/components/basic/VolForm.vue";
import KindEditor from "@/components/kindeditor/KindEditor.vue";
export default {
  components: {
    VolBox,
    VolForm,
    VolHeader,
    KindEditor: KindEditor
  },
  methods: {
    getContent() {
      return this.$refs.editor.getContent();
    },
    setContent(content) {
      if (this.$refs.editor) {
        this.content = content;
        this.$refs.editor.setContent(content);
      }
    }
  },
  mounted() {},
  data() {
    return {
      titl:'',
      content: ``, //文本编辑器内容
      formFileds1: { 
        Title: "创业板指走低跌0.5% 手机游戏板块逆势大涨" 
      },
      formRules1: [
        [
          {
            title: "简介",
            required: true,
            field: "Title",
            type: "text"
          }
        ] 
      ]
    };
  }
};
</script>
<style lang="less" scoped>
.content {
    padding: 20px 50px;
    min-height: 400px;
    background: white;
}
.v-kind {
  > label {
    color: #939394;
    padding: 10px 12px 10px 0;
    text-align: right;
    width: 90px;
    line-height: 450px;
  }
  display: flex;
  > div {
    flex: 1;
  }
}
</style>